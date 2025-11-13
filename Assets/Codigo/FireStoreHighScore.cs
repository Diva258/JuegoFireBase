using Firebase.Firestore;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using TMPro;

public class FirestoreHighScore : MonoBehaviour
{
    private FirebaseFirestore db;

    [Header("UI References")]
    public TMP_Text highScoresText; // Assign in the Muerte scene
    public int maxScoresToShow = 5;

    void Awake()
    {
        db = FirebaseFirestore.DefaultInstance;
    }

    public async Task SubmitScore(string username, int score)
    {
        if (string.IsNullOrEmpty(username))
        {
            Debug.LogWarning("Username is empty. Score not submitted.");
            return;
        }

        string docId = System.DateTime.UtcNow.Ticks.ToString();

        Dictionary<string, object> highScoreData = new Dictionary<string, object>
        {
            { "username", username },
            { "score", score },
            { "timestamp", System.DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss") }
        };

        try
        {
            DocumentReference docRef = db.Collection("HighScore").Document(docId);
            await docRef.SetAsync(highScoreData);
            Debug.Log($"✅ Score submitted: {username} - {score}");
        }
        catch (System.Exception e)
        {
            Debug.LogError("❌ Error submitting score: " + e);
        }
    }

    public async void DisplayHighScores()
    {
        if (highScoresText == null)
        {
            Debug.LogWarning("No TMP_Text assigned for high scores display!");
            return;
        }

        highScoresText.text = "Loading high scores...";

        Query query = db.Collection("HighScore")
            .OrderByDescending("score")
            .Limit(maxScoresToShow);

        QuerySnapshot snapshot = await query.GetSnapshotAsync();

        string highScoreList = "🏆 Top Scores 🏆\n\n";
        int rank = 1;

        foreach (DocumentSnapshot doc in snapshot.Documents)
        {
            Dictionary<string, object> data = doc.ToDictionary();
            string name = data.ContainsKey("username") ? data["username"].ToString() : "Unknown";
            int score = data.ContainsKey("score") ? int.Parse(data["score"].ToString()) : 0;

            highScoreList += $"{rank}. {name} — {score}\n";
            rank++;
        }

        highScoresText.text = highScoreList;
    }
}
