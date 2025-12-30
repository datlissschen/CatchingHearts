using UnityEngine;

public class HeartLogic : MonoBehaviour
{
    void Update()
    {
        if (transform.position.y < -10) Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Player")
        {
            // Tell the player to add score
            other.GetComponent<PlayerMovement>().AddScore();
            
            // Destroy self
            Destroy(gameObject);
        }
    }
}