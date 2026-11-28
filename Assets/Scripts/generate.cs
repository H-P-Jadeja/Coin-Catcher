using UnityEngine;

public class generate : MonoBehaviour
{
    [Header("Spawn Settings")]
    public float spawnInterval = 1f;
    public float minX = -7f;
    public float maxX = 7f;
    public float spawnY = 5.5f;

    [Header("Prefabs")]
    public GameObject coinPrefab;
    public GameObject bombPrefab;

    [Header("Probabilities")]
    [Range(0f, 1f)]
    public float coinChance = 0.75f; // 75% chance coin, 25% chance bomb

    private float timer = 0f;

    private void Start()
    {
        timer = spawnInterval * 0.5f; // Initial small delay before first spawn
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
        {
            return;
        }

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnItem();
        }
    }

    public void SpawnItem()
    {
        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

        bool spawnCoin = Random.value <= coinChance;
        GameObject prefabToSpawn = spawnCoin ? coinPrefab : bombPrefab;

        if (prefabToSpawn != null)
        {
            GameObject spawned = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
            Item item = spawned.GetComponent<Item>();
            if (item != null)
            {
                item.itemType = spawnCoin ? Item.ItemType.Coin : Item.ItemType.Bomb;
            }
        }
        else
        {
            // Fallback: procedurally create item if prefab reference is missing
            CreateFallbackItem(spawnPos, spawnCoin);
        }
    }

    private void CreateFallbackItem(Vector3 position, bool isCoin)
    {
        GameObject itemGo = new GameObject(isCoin ? "Coin" : "Bomb");
        itemGo.transform.position = position;
        itemGo.tag = isCoin ? "Coin" : "Bomb";

        SpriteRenderer sr = itemGo.AddComponent<SpriteRenderer>();
        // Use Unity's built-in 2D circle sprite if available
        Sprite circleSprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/Knob.psd");
        if (circleSprite != null)
        {
            sr.sprite = circleSprite;
        }
        sr.color = isCoin ? new Color(1f, 0.84f, 0f) : new Color(0.15f, 0.15f, 0.15f);

        CircleCollider2D col = itemGo.AddComponent<CircleCollider2D>();
        col.radius = 0.45f;
        col.isTrigger = true;

        Rigidbody2D rb = itemGo.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        Item item = itemGo.AddComponent<Item>();
        item.itemType = isCoin ? Item.ItemType.Coin : Item.ItemType.Bomb;
        item.fallSpeed = 4f;
    }
}
