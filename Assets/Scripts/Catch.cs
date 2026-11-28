using UnityEngine;

public class Catch : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 8f;
    public float limit = 7.5f;

    private void Awake()
    {
        // Ensure BoxCollider2D is present and configured as trigger
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col == null)
        {
            col = gameObject.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1f, 1f);
        }
        else
        {
            col.isTrigger = true;
        }

        // Ensure Rigidbody2D is present (Kinematic) so 2D trigger events fire reliably
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
        }
    }

    private void Update()
    {
        // Don't move if game is over
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
        {
            return;
        }

        float input = 0f;

        // Support Old Input System axes and direct KeyCodes
        try
        {
            input = Input.GetAxisRaw("Horizontal");
        }
        catch
        {
            // Fallback for new Input System when Axis is not mapped
        }

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            input = -1f;
        }
        else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            input = 1f;
        }

        transform.position += Vector3.right * (input * moveSpeed * Time.deltaTime);

        // Clamp within horizontal screen boundaries
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -limit, limit);
        transform.position = pos;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        ProcessInteraction(collider.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ProcessInteraction(collision.gameObject);
    }

    private void ProcessInteraction(GameObject target)
    {
        Item item = target.GetComponent<Item>();
        if (item != null)
        {
            // Item's OnTriggerEnter2D will handle collection and score
            return;
        }

        // Fallback for items without Item script
        if (target.CompareTag("Coin"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(1);
            }
            Destroy(target);
        }
        else if (target.CompareTag("Bomb"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver();
            }
            Destroy(target);
        }
    }
}
