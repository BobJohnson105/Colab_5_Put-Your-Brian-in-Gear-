using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class DialogueOptionScript : MonoBehaviour,  IPointerClickHandler, IPointerEnterHandler
{
    public ParticleSystem tenticleSystem;
    public GameObject optionBox;
    
    private float launchForce = 0.2f;
    //private float tumbleForce = 0.1f;

    private DialogueDisplayManager dialogueDisplayManagerScript;

    private Rigidbody rb;

    public WordData wordDataRef;

    public TextMeshPro optionText;

    private int currentWordNeededNumber;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PushBox();

        dialogueDisplayManagerScript = FindAnyObjectByType<DialogueDisplayManager>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Clicked");
        tenticleSystem.Play();
        Destroy(optionBox);
        StartCoroutine("DestroyObject");
        dialogueDisplayManagerScript.UpdateSpeechText(wordDataRef.assignedWord);
        dialogueDisplayManagerScript.CheckIsRightWord(wordDataRef.orderInSentance, wordDataRef.isHumanWord);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        launchForce = 2f;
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

    // Update is called once per frame
    void Update()
    {
        
    }
}
