using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class DialogueOptionScript : MonoBehaviour,  IPointerClickHandler, IPointerEnterHandler
{
    public ParticleSystem tenticleSystem;
    public Renderer optionBoxRenderer;
    public GameObject optionBox;

    public Material m_MainMaterial, m_Noise;

    private float launchForce = 0.2f;
    //private float tumbleForce = 0.1f;

    private DialogueDisplayManager dialogueDisplayManagerScript;

    private Rigidbody rb;

    public WordData wordDataRef;

    public TextMeshPro optionText;

    private int currentWordNeededNumber;

    //Timer variables
    private float noiseTimer;
    [SerializeField] float noiseTimerMax = 1f;
    private float activityTimer;
    private float activityTimerMax;
    private float alphaValue;
    private float minimumAlphaValue = 0.2f;

    public bool noiseTimerOn;
    public bool alphaIncreasingOn;
    public bool alphaDecreasingOn;
    public bool activityTimerOn;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

    }

    void Start()
    {
        alphaIncreasingOn = false;
        alphaDecreasingOn = false;
        alphaValue = minimumAlphaValue;

        PushBox();

        dialogueDisplayManagerScript = FindAnyObjectByType<DialogueDisplayManager>();

        //noiseTimerOn = false;
        //activityTimerOn = false;

        //optionBoxRenderer.material = m_MainMaterial;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Clicked");
        Destroy(optionBox);
        tenticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        StartCoroutine("DestroyObject");
        dialogueDisplayManagerScript.UpdateSpeechText(wordDataRef.assignedWord);
        dialogueDisplayManagerScript.CheckIsRightWord(wordDataRef.orderInSentance, wordDataRef.isHumanWord);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        launchForce = 4f;
        //tumbleForce = 0.5f;
        PushBox();
    }

    public void UpdateDialogueOption()
    {
        
        optionText.text = wordDataRef.assignedWord;
    }

    public IEnumerator DestroyObject()
    {
        yield return new WaitForSeconds(5);
        Destroy(gameObject);
    }

    private void PushBox()
    {
        if (rb != null)
        {
            // Send in random direction
            Vector3 randomDirection = Random.insideUnitSphere.normalized;
            rb.AddForce(randomDirection * launchForce, ForceMode.Impulse);

            // random rotational spin
            //Vector3 randomTorque = Random.insideUnitSphere * tumbleForce;
            //rb.AddTorque(randomTorque, ForceMode.Impulse);
        }
    }

    void ActiviateNoise()
    {
        //tenticleSystem.gameobject.SetActive(true);
        tenticleSystem.Play();
        optionBoxRenderer.material = m_Noise;
        alphaValue = minimumAlphaValue;
        alphaIncreasingOn = true;
        alphaDecreasingOn = false;
        StartCoroutine(HideNoise());
        //alphaIncreasingOn = false;
        //alphaDecreasingOn = true;
        
    }



    private IEnumerator HideNoise()
    {
        yield return new WaitForSeconds(1f);
        alphaIncreasingOn = false;
        //alphaValue = 1f;
        alphaDecreasingOn = true;
        yield return new WaitForSeconds(1f);
        tenticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        //optionBoxRenderer.material = m_MainMaterial;
        noiseTimerOn = true;
        alphaDecreasingOn = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (noiseTimerOn)
        {
            noiseTimer = noiseTimer + Time.deltaTime;

            if (noiseTimer > noiseTimerMax && optionBox != null)
            {
                noiseTimer = 0f;
                noiseTimerOn = false;
                ActiviateNoise();
            }
            
        }
        if(alphaIncreasingOn && alphaValue >= minimumAlphaValue && alphaValue < 0.8f)
        {
            alphaValue = alphaValue + Time.deltaTime;
            m_Noise.SetFloat("_alpha_transparency", alphaValue);
        }
        else if(alphaDecreasingOn && alphaValue >= minimumAlphaValue)
        {
            alphaValue = alphaValue - Time.deltaTime;
            m_Noise.SetFloat("_alpha_transparency", alphaValue);
        }

    }


}
