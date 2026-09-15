using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuHandler : MonoBehaviour
{
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;
    void Start()
    {
        int finalScore = PlayerPrefs.GetInt("CurrentScore", 0);
        int highScore = PlayerPrefs.GetInt("HighScore", 0);

        if (finalScoreText != null) finalScoreText.text = "Score: " + finalScore;
        if (highScoreText != null) highScoreText.text = "High Score: " + highScore;
    }
    public void StartGame()
    {
        SceneManager.LoadSceneAsync("GamePlayScene");
    }

    
}
