using Firebase.Firestore;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class FirestoreHighScore : MonoBehaviour
{
    private FirebaseFirestore db;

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
            Debug.Log($"Score submitted: {username} - {score}");
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error submitting score: " + e);
        }
    }
}
