using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogueDisplayManager : MonoBehaviour
{
    public int currentWordNumber;

    public static bool returningFromDialogue = false;

    public TextMeshProUGUI speechText_1;
    public TextMeshProUGUI speechText_2;
    public TextMeshProUGUI speechText_3;
    public TextMeshProUGUI speechText_4;
    public TextMeshProUGUI speechText_5;

    private TextMeshProUGUI currentEditingText;

    private SuspicionMeter suspicionMeterScript;
    private EventSystem eventSystemScript;

    void Start()
    {
        //speechText_1.gameObject.SetActive(false);
        //speechText_2.gameObject.SetActive(false);
        //speechText_3.gameObject.SetActive(false);
        //speechText_4.gameObject.SetActive(false);
        //speechText_5.gameObject.SetActive(false);

        currentWordNumber = 0;

        suspicionMeterScript = FindAnyObjectByType<SuspicionMeter>();
        
    }

   public void UpdateSpeechText(string newText)
   {
        currentWordNumber++;

        switch (currentWordNumber)
        {
            case 1:
                speechText_1.text = newText;
                currentEditingText = speechText_1;
                break;
            case 2:
                speechText_2.text = newText;
                currentEditingText = speechText_2;
                break;
            case 3:
                speechText_3.text = newText;
                currentEditingText = speechText_3;
                break;
            case 4:
                speechText_4.text = newText;
                currentEditingText = speechText_4;
                break;
            case 5:
                speechText_5.text = newText;
                currentEditingText = speechText_5;
                FinishDialogueActivity();
                break;

        } 
       

    }


    public void CheckIsRightWord(int orderInSentance, bool isHumanWord)
    {
        if (orderInSentance == currentWordNumber && isHumanWord)
        {
            Debug.Log("Correct word");
            currentEditingText.color = new Color32(136, 186, 58, 255);
        }

        else
        {
            Debug.Log("Incorrect Word");
           currentEditingText.color = new Color32(186, 81, 58, 255);
            suspicionMeterScript.IncreaseSuspicion(5);
        }
    }

    public void ShowUI()
    {
        speechText_1.gameObject.SetActive(true);
        speechText_2.gameObject.SetActive(true);
        speechText_3.gameObject.SetActive(true);
        speechText_4.gameObject.SetActive(true);
        speechText_5.gameObject.SetActive(true);
    }

    public void FinishDialogueActivity()
    {
        DialogueOptionScript[] allDialogueOptions = FindObjectsOfType<DialogueOptionScript>();

        foreach(DialogueOptionScript option in allDialogueOptions)
        {
            option.DestroyObject();
        }

       speechText_1 = null;
       speechText_2 = null;
       speechText_3 = null;
       speechText_4 = null;
       speechText_5 = null;

        returningFromDialogue = true;

        if (PlayerManager.instance != null)
        {
            PlayerManager.instance.isPaused = false;
        }

        SceneManager.UnloadSceneAsync("FloatingObjects");
    }
}
