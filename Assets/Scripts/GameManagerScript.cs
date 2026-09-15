using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public int currentWaveAmount = 4;
    private int activeAsteroids = 0;

    public int score = 0;
    public float PlayerLives = 3f;
    
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;

    void Start()
    {
        SpawnWave();
    }

    public void SpawnWave() 
    {
        activeAsteroids = currentWaveAmount;
        for (int i = 0; i < currentWaveAmount; i++)
        {
            Vector2 spawnDirection = Random.insideUnitCircle.normalized;
            Instantiate(asteroidPrefab, spawnDirection * 9f, Quaternion.identity);
        }   
    }

    public void AsteroidDestroyed(int splitsLeft) {
        score += 10;
        scoreText.text = "Score: " + score;

        activeAsteroids -= 1;
        if (splitsLeft > 0) {
            activeAsteroids += 2;
        }

        // Wave complete!
        if (activeAsteroids <= 0) {
            currentWaveAmount += 1;
            Invoke("SpawnWave", 2f);
        }
    }
    
    public void PlayerHit() {
        if (PlayerLives <= 0) return;

        PlayerLives -= 1;
        livesText.text = "Lives: " + PlayerLives;
        
        if (PlayerLives <= 0) {
            PlayerPrefs.SetInt("CurrentScore", score);
            
            int highScore = PlayerPrefs.GetInt("HighScore", 0);
            if (score > highScore) {
                PlayerPrefs.SetInt("HighScore", score);
            }
            PlayerPrefs.Save();

            SceneManager.LoadSceneAsync("GameOverScene");
        }
    }
}