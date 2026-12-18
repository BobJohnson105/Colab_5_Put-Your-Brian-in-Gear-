using UnityEngine;
using UnityEngine.SceneManagement;

public class EventDetector : MonoBehaviour
{
    private bool inStopArea;
    private bool dialogueTriggered;
    private float timer;

    private DialogueDisplayManager dialogueDisplayManagerScript;
    private SuspicionMeter suspicionMeterScript;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("StopArea"))
        {
            if (other.TryGetComponent(out EventTrigger eventTrigger))
            {
                DialogueInstantiator.currentEvent = eventTrigger.triggeredEvent;

                // Disables the assigned trigger object if one was dragged into the Inspector
                if (eventTrigger.trigger != null)
                {
                    eventTrigger.trigger.SetActive(false);
                }
            }
            

            other.gameObject.SetActive(false);

            PlayerManager.instance.isPaused = true;

            SceneManager.LoadScene("FloatingObjects", LoadSceneMode.Additive);
        }
    }
}
