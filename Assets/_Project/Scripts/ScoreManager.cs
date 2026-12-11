using UnityEngine;

// Keeps the score. There is one ScoreManager in the scene,
// and other scripts reach it through ScoreManager.Instance.
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    public int Score { get; private set; }

    void Awake() => Instance = this;

    public void AddPoints(int amount)
    {
        Score += amount;
        Debug.Log($"Score: {Score}");   // shown in the Console until we add the UI in Part 9
    }
}
