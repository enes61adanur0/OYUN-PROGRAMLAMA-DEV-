using UnityEngine;

public class BirdyReal : MonoBehaviour
{
    public bool isDead;
    public float velocity = 1f;
    public Rigidbody2D rb2d;
    public GameManager managergame;

    
    public GameObject gameOverPanel;
   

    void Start()
    {
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    void Update()
    {
        // ZIPLAMA
        if (!isDead && Input.GetMouseButtonDown(0))
        {
            rb2d.linearVelocity = Vector2.up * velocity;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.name == "score area" && managergame != null)
        {
            managergame.UpdateScore();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "DeadArea")
        {
            GameOver();
        }
    }

    void GameOver()
    {
        isDead = true;
        Time.timeScale = 0; // OyuN duracak bunla

        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }
}