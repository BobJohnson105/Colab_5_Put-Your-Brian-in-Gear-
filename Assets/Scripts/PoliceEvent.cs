using UnityEngine;

public class PoliceEvent : MonoBehaviour
{
    [SerializeField] BoxCollider StopArea;

    private bool inStopArea;
    private bool dialogueTriggered;

    private float timer;
    [SerializeField] float timeToStop = 3f;

    private DialogueInstantiator dialogueInstantiatorScript;
    private SuspicionMeter suspicionMeterScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       if(inStopArea && !dialogueTriggered)
       {
            timer = +Time.deltaTime;

        if (timer >= timeToStop)
        {
          timer = 0;
          dialogueInstantiatorScript.SpawnAllOptions();
          dialogueTriggered = true;
        }

       }
       else
        {
            timer = 0;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider == StopArea)
        {
            Debug.Log("Entered Stop Area");

            dialogueInstantiatorScript = FindAnyObjectByType<DialogueInstantiator>();
            suspicionMeterScript = FindAnyObjectByType<SuspicionMeter>();

            inStopArea = true;


        }


    }

    private void OnCollisionExit(Collision collision)
    {
        Debug.Log("Failed");

        inStopArea = false;

        suspicionMeterScript.IncreaseSuspicion(10);
    }
    
}
