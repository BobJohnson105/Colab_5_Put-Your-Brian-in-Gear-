using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {
    private static GameManager gameManager;
    private float score;
    [SerializeField] private float gameOverDuration;
    [SerializeField] private Canvas MainUICanvas;
    [SerializeField] private Canvas gameOverCanvas;
    [SerializeField] private SceneAsset sceneToLoad;
    private bool gameActive;

    void Start() {
        gameManager = this;
        gameActive = true;
    }

    void Update() {
        if(gameActive) {
            UpdateScore(Time.deltaTime);
        }
        UIManager.NewUIEvent(1, "", score);
    }
    
    public static void GameOver() {
        if(gameManager.gameActive == true) {
            gameManager.gameActive = false;
            gameManager.StartCoroutine(gameManager.GameOverUI());
        }
    }

    public static void UpdateScore(float amount) {
        gameManager.score += amount;
    }

    private IEnumerator GameOverUI() {
        MainUICanvas.transform.gameObject.SetActive(false);
        gameOverCanvas.transform.gameObject.SetActive(true);
        UIManager.NewUIEvent(2, "", score);
        yield return new WaitForSeconds(gameOverDuration);
        SceneManager.LoadScene(sceneToLoad.name);
    }
}
