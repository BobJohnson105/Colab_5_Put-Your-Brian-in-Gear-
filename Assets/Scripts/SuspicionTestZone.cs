using UnityEngine;

public class SuspicionTestZone : MonoBehaviour {
    private bool TestingAHHHH = false;

    void OnTriggerEnter(Collider other) {
        if(!TestingAHHHH) {
            TestingAHHHH = true;
            EventSystem.EventOver(false, 25.0f);
        }
        Destroy(this.gameObject);
    }
}
