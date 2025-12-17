using UnityEngine;
using UnityEngine.SceneManagement;


public class CanvasManager : MonoBehaviour
{
    GameManager gameManager;
    [SerializeField] GameObject gameOverScreen;
    [SerializeField] GameObject gameStartScreen;
    [SerializeField] TMPro.TMP_Text gameOverText;

    public void StartGame()
    {
        LoadScene();
        gameStartScreen.SetActive(false);
    }
    public void ReturnToLobby()
    {
        ReturnToLobbyAsync();
    }
    async void ReturnToLobbyAsync()
    {
        await SceneManager.UnloadSceneAsync("Scenes/Gameplay");
        gameOverScreen.SetActive(false);
        gameStartScreen.SetActive(true);
    }
    async void LoadScene()
    {
        await SceneManager.LoadSceneAsync("Scenes/Gameplay",LoadSceneMode.Additive);
        gameManager = GameObject.FindGameObjectWithTag("GameManager")?.GetComponent<GameManager>();
        gameManager.onGameEnd += handleGameEnd;
    }

    public void handleGameEnd(GameState gameState)
    {
        gameOverScreen.SetActive(true);
        int score = gameManager.GetCurrentScore();
        gameOverText.text = $"Game Over! \n Your Score Is : {score}";
    }
}
