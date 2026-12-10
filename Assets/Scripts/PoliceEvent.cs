using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PoliceEvent : MonoBehaviour
{
    //[SerializeField] BoxCollider StopArea;

    private bool inStopArea;
    private bool dialogueTriggered;

    private float timer;
    [SerializeField] float timeToStop = 0f;

    private DialogueInstantiator dialogueInstantiatorScript;
    private DialogueDisplayManager dialogueDisplayManagerScript;
    private SuspicionMeter suspicionMeterScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       //if(inStopArea && !dialogueTriggered)
       //{
       //     timer += Time.deltaTime;

       // if (timer >= timeToStop)
       // {
       //   timer = 0;
       //   dialogueInstantiatorScript.SpawnAllOptions();
       //   dialogueTriggered = true;
       // }

       //}
       //else
       // {
       //     timer = 0;
       // }
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("StopArea"))
        {
            SceneManager.LoadScene("FloatingObjects");
            Debug.Log("Collision_StopArea");
        }

    }

    private void OnTriggerExit(Collider other)
    {
        //if (other.CompareTag("StopArea"))
        //{
        //    Debug.Log("Exited Stop Area");
        //    inStopArea = false;

        //    if (!dialogueTriggered && suspicionMeterScript != null)
        //    {
        //        Debug.Log("Failed");
        //        suspicionMeterScript.IncreaseSuspicion(10);
        //    }
        //}
    }

}
