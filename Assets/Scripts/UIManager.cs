using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour {
    public TMP_Text SuspicionText;
    public TMP_Text scoreText;
    public TMP_Text scoreEndText;
    private static UIManager uiManager;

    void Start() {
        uiManager = this;
    }

    public static void NewUIEvent(int ID, string stringValue = "", float floatValue = 0.0f) {
        switch(ID) {
            case 0:
                uiManager.UpdateSusText(floatValue);
            break;
            case 1:
                uiManager.UpdateScoreText(floatValue);
            break;
            case 2:
                uiManager.UpdateScoreEndText(floatValue);
                break;
            default:
                Debug.LogError("Out of bounds UI Manager Event ID!");
            break;
        }
    }

    private void UpdateSusText(float value) {
        SuspicionText.text = "Suspicion: "+value.ToString();
    }

    private void UpdateScoreText(float value) {
        scoreText.text = "Score: "+value.ToString();
    }

    private void UpdateScoreEndText(float value)
    {
        scoreEndText.text = "Score: " + value.ToString();
    }

}
