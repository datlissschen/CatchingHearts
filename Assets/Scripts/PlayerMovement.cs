using UnityEngine;
using TMPro; 

public class PlayerMovement : MonoBehaviour
{
    public float speed = 10f;
    public GameObject winScreen;
    
    public TextMeshProUGUI scoreText; 

    public int score = 0;
    private float screenWidth;

    void Start()
    {
        screenWidth = Camera.main.aspect * Camera.main.orthographicSize;
        if(winScreen != null) winScreen.SetActive(false);
        
        UpdateScoreDisplay();
    }

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        transform.Translate(Vector2.right * moveX * speed * Time.deltaTime);
        
        float clampedX = Mathf.Clamp(transform.position.x, -screenWidth, screenWidth);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

    public void AddScore()
    {
        score++;
        
        UpdateScoreDisplay();

        if (score >= 356) 
        {
            if(winScreen != null) winScreen.SetActive(true);
            Time.timeScale = 0;
        }
    }

    void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = "Hearts: " + score;
        }
    }
}