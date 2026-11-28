using UnityEngine;

public class Item : MonoBehaviour
{
    public enum ItemType
    {
        Coin,
        Bomb
    }

    [Header("Item Configuration")]
    public ItemType itemType = ItemType.Coin;
    public float fallSpeed = 4f;
    public int scoreValue = 1;

    private bool isCollected = false;

    private void Start()
    {
        // Ensure Rigidbody2D has no gravity override interfering with controlled fall
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0f;
        }

        // Ensure collider is a trigger
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void Update()
    {
        // Move item downward consistently
        transform.position += Vector3.down * (fallSpeed * Time.deltaTime);

        // Clean up if it falls past the bottom of the screen
        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleCollision(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleCollision(collision.gameObject);
    }

    private void HandleCollision(GameObject other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player") || other.GetComponent<Catch>() != null)
        {
            isCollected = true;

            if (itemType == ItemType.Coin)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddScore(scoreValue);
                }
            }
            else if (itemType == ItemType.Bomb)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.GameOver();
                }
            }

            Destroy(gameObject);
        }
    }
}
