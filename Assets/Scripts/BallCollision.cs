using UnityEngine;

public class BallCollision : MonoBehaviour
{
    GameManager gameManager;
    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("block"))
        {
            Destroy(collision.gameObject);
            gameManager.DeCreaseBlock();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        gameManager.RestartScene();
    }

}
