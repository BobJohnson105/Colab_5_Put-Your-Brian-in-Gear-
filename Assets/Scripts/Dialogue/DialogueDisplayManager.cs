using TMPro;
using UnityEngine;

public class DialogueDisplayManager : MonoBehaviour
{
    public DialogueOptionScript dialogueOptionScript;
    
    public TextMeshProUGUI speechText_1;
    public TextMeshProUGUI speechText_2;
    public TextMeshProUGUI speechText_3;
    public TextMeshProUGUI speechText_4;
    public TextMeshProUGUI speechText_5;

   public void UpdateSpeechText(string newText)
   {
        switch (dialogueOptionScript.currentWordNumber)
        {
            case 1:
                speechText_1.text = newText;
                break;



        }
        
        
        
    }
}
