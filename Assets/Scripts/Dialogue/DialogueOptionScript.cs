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

    public bool noiseTimerOn;
    public bool activityTimerOn;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

    }

    void Start()
    {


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
        StartCoroutine(HideNoise());
    }

    private IEnumerator HideNoise()
    {
        yield return new WaitForSeconds(2);
        tenticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        optionBoxRenderer.material = m_MainMaterial;
        noiseTimerOn = true;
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

    }


}
