using System;
using UnityEngine;
using TMPro;

public class DialogueInstantiator : MonoBehaviour
{
    public GameObject dialogueOptionPrefab;

    public TextMeshProUGUI correctSentanceText;

    [Header("Spawn Area")]
    public Vector3 spawnCenter = Vector3.zero;
    public Vector3 spawnSize = new Vector3(4f, 2f, 0f); 

    private WordData[] policeWordData;
    private WordData[] hitchhikerWordData;

    public static EventType currentEvent;

    void Start()
    {
        policeWordData = Resources.LoadAll<WordData>("PoliceOptions");
        hitchhikerWordData = Resources.LoadAll<WordData>("HitchhikerOptions");

        SpawnAllOptions();
    }

    public void SpawnAllOptions()
    { 

        WordData[] dataToSpawn = null;


        Debug.Log("Spawn Options");

        if (currentEvent == EventType.Police)
        {
            dataToSpawn = policeWordData;
            correctSentanceText.text = ("Hi officer, Here's my ID");
        }
        else if (currentEvent == EventType.Hitchhiker)
        {
            dataToSpawn = hitchhikerWordData;
            correctSentanceText.text = ("Sorry, Can't give you lift");
        }


        if (dataToSpawn == null) return;


        int index = 0;
        foreach (WordData data in dataToSpawn)
        {
            InstantiateDialogueOption(data);
            index++;
        }
    }

    public void InstantiateDialogueOption(WordData data)
    {
        
        GameObject newOption = Instantiate(dialogueOptionPrefab,GetRandomWorldPosition(),transform.rotation,transform);

        DialogueOptionScript optionScript = newOption.GetComponent<DialogueOptionScript>();
        if (optionScript != null)
        {
            optionScript.wordDataRef = data;
            optionScript.UpdateDialogueOption();

            optionScript.noiseTimerOn = true;
            optionScript.activityTimerOn = true;
        }
    }

    private Vector3 GetRandomWorldPosition()
    {
        Vector3 half = spawnSize * 0.5f;

        Vector3 localPoint = spawnCenter + new Vector3
        (
            UnityEngine.Random.Range(-half.x, half.x),
            UnityEngine.Random.Range(-half.y, half.y),
            UnityEngine.Random.Range(-half.z, half.z)
        );

        return transform.TransformPoint(localPoint);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(spawnCenter, spawnSize);
    }

}