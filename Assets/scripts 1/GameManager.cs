using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement; 

public class GameManager : MonoBehaviour
{
    public int score;
    public TextMeshProUGUI scoreText;

    public void UpdateScore()
    {
        score++;
        scoreText.text = score.ToString();
    }

    
    public void RestartGame()
    {
        
        Time.timeScale = 1;

        //baþtan yükleMESÝ LAZIM
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}