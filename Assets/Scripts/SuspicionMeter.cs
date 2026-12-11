using UnityEngine;

public class SuspicionMeter : MonoBehaviour
{
    private float suspicion;
    [SerializeField] private float decayTimer;
    [SerializeField] private bool toggleDecay;
    [SerializeField] private float maxSuspicion = 100;
    private bool timerToggle;
    private bool decayToggle;
    private float value;

    void Update() {
        //Update and Update and Update and Update and Update and Update and Update and Update and Update and Update and Update and Update and...
        if (decayToggle && toggleDecay) {
            DecaySuspicion();
        }
        if (timerToggle) {
            Timer();
        }
    }

    public void IncreaseSuspicion(float amount) {
        //Sus go up.
        value = decayTimer;
        timerToggle = true;
        decayToggle = false;
        suspicion = Mathf.Clamp(suspicion + amount, 0.0f, 100.0f);
        UpdateUI();
        CheckOver();
    }

    public void DecreaseSus(float amount) {
        //Sus go down.
        suspicion = Mathf.Clamp(suspicion - amount, 0.0f, 100.0f);
        UpdateUI();
    }

    private void DecaySuspicion() {
        //Sus go down, but over time.
        if (suspicion > 0.0f) {
            DecreaseSus(Time.deltaTime);
        } else {
            decayToggle = false;
        }
        UpdateUI();
    }

    private void Timer() {
        //Timer
        if (value > 0.1f)
        {
            value -= Time.deltaTime;
        }
        else {
            timerToggle = false;
            decayToggle = true;
        }
    }

    private void UpdateUI() {
        UIManager.NewUIEvent(0, "", suspicion);
    }

    public float GetSuspicion() {
        return suspicion;
    }

    private void CheckOver() {
        if(suspicion >= maxSuspicion) {
            GameManager.GameOver();
        }
    }
}
