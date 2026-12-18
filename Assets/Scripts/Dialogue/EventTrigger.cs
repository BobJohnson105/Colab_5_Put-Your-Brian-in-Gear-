using UnityEngine;
public enum EventType
{
    Police,
    Hitchhiker,
    GasStation
}

public class EventTrigger : MonoBehaviour
{
    public EventType triggeredEvent;

    // So can get rid of when finished dialogue activity
    public GameObject trigger;
}
