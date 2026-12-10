using UnityEngine;
using TMPro;
using System;

public class UIManager : MonoBehaviour {
    public TMP_Text SusText;
    private static UIManager uiManager;

    void Start() {
        uiManager = this;
    }

    public static void NewUIEvent(int ID, string stringValue = "", float floatValue = 0.0f) {
        switch(ID) {
            case 0:
                uiManager.UpdateSusText(floatValue);
            break;
            default:
                Debug.LogError("Out of bounds UI Manager Event ID!");
            break;
        }
    }

    public void UpdateSusText(float value) {
        SusText.text = "Suspicion: "+value.ToString();
    }
}
