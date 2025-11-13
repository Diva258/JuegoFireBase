using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MeteoriteSpawner : MonoBehaviour
{
    [Header("Meteorite Settings")]
    public GameObject meteoritePrefab;
    public float spawnInterval = 2f;
    public float xMin = -8f;
    public float xMax = 8f;
    public float ySpawn = 6f;
    public float meteoriteGravity = 1f;
    public int points = 10;
    public float scoreZoneY = -4f;
    public float destroyY = -6f;

    [Header("UI")]
    public TMP_Text scoreText;

    private float timer = 0f;
    private int score = 0;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnMeteorite();
            timer = 0f;
        }
    }

    void SpawnMeteorite()
    {
        float randomX = Random.Range(xMin, xMax);
        Vector3 spawnPos = new Vector3(randomX, ySpawn, 0f);

        GameObject meteor = Instantiate(meteoritePrefab, spawnPos, Quaternion.identity);

        // Rigidbody2D
        Rigidbody2D rb = meteor.GetComponent<Rigidbody2D>();
        if (rb == null) rb = meteor.AddComponent<Rigidbody2D>();
        rb.gravityScale = meteoriteGravity;

        // Collider2D as trigger
        Collider2D col = meteor.GetComponent<Collider2D>();
        if (col == null) col = meteor.AddComponent<CircleCollider2D>();
        col.isTrigger = true;

        // Add MeteoriteBehavior
        MeteoriteBehavior behavior = meteor.AddComponent<MeteoriteBehavior>();
        behavior.Setup(this, points, scoreZoneY, destroyY);
    }

    public void AddPoints(int value)
    {
        score += value;
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }
}

public class MeteoriteBehavior : MonoBehaviour
{
    private MeteoriteSpawner spawner;
    private int points;
    private float scoreZoneY;
    private float destroyY;
    private bool scored = false;

    public void Setup(MeteoriteSpawner spawnerRef, int pointsValue, float scoreY, float destroyYPos)
    {
        spawner = spawnerRef;
        points = pointsValue;
        scoreZoneY = scoreY;
        destroyY = destroyYPos;
    }

    void Update()
    {
        // Score points if it passes the score zone
        if (!scored && transform.position.y <= scoreZoneY)
        {
            spawner.AddPoints(points);
            scored = true;
        }

        // Destroy off-screen
        if (transform.position.y <= destroyY)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Load death scene
            SceneManager.LoadScene("Muerte");
        }
    }
}
