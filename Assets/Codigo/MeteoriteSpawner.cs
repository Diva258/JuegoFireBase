using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Threading.Tasks;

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
    public TMP_InputField usernameInput;

    [Header("Firestore")]
    public FirestoreHighScore firestore;

    private float timer = 0f;
    private int score = 0;
    private List<GameObject> meteorites = new List<GameObject>();

    // 🧠 Prevents multiple death uploads
    private bool hasDied = false;

    void Start()
    {
        hasDied = false;
        UpdateScoreUI();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnMeteorite();
            timer = 0f;
        }

        for (int i = meteorites.Count - 1; i >= 0; i--)
        {
            GameObject meteor = meteorites[i];
            if (meteor == null)
            {
                meteorites.RemoveAt(i);
                continue;
            }

            Meteorite meteorScript = meteor.GetComponent<Meteorite>();

            // ✅ Add score once per meteorite passing the scoring zone
            if (meteor.transform.position.y <= scoreZoneY && meteorScript != null && !meteorScript.hasScored)
            {
                AddPoints(points);
                meteorScript.hasScored = true;
            }

            // ✅ Destroy off-screen
            if (meteor.transform.position.y <= destroyY)
            {
                Destroy(meteor);
                meteorites.RemoveAt(i);
                continue;
            }

            // ✅ Collision detection with player (only once)
            if (!hasDied)
            {
                Collider2D meteorCol = meteor.GetComponent<Collider2D>();
                Collider2D playerCol = GameObject.FindWithTag("Player")?.GetComponent<Collider2D>();
                if (meteorCol != null && playerCol != null && meteorCol.IsTouching(playerCol))
                {
                    hasDied = true;
                    _ = PlayerHit();
                }
            }
        }
    }

    void SpawnMeteorite()
    {
        float randomX = Random.Range(xMin, xMax);
        Vector3 spawnPos = new Vector3(randomX, ySpawn, 0f);

        GameObject meteor = Instantiate(meteoritePrefab, spawnPos, Quaternion.identity);

        if (meteor.GetComponent<Meteorite>() == null)
            meteor.AddComponent<Meteorite>();

        Rigidbody2D rb = meteor.GetComponent<Rigidbody2D>();
        if (rb == null) rb = meteor.AddComponent<Rigidbody2D>();
        rb.gravityScale = meteoriteGravity;

        Collider2D col = meteor.GetComponent<Collider2D>();
        if (col == null) col = meteor.AddComponent<CircleCollider2D>();
        col.isTrigger = true;

        meteorites.Add(meteor);
    }

    public void AddPoints(int value)
    {
        score += value;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    private async Task PlayerHit()
    {
        string usernameToSubmit = PlayerData.username;

        if (firestore != null)
        {
            await firestore.SubmitScore(usernameToSubmit, score);
        }
        else
        {
            Debug.LogWarning("FirestoreHighScore reference is missing!");
        }

        PlayerData.lastScore = score;

        // 🕐 Small delay to ensure upload completes before scene load
        await Task.Delay(400);

        SceneManager.LoadScene("Muerte");
    }
}
