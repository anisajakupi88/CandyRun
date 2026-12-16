using TMPro;
using UnityEngine;

// Keeps the score, shows it on the HUD, and saves the best score.
// There is one ScoreManager in the scene; other scripts reach it through ScoreManager.Instance.
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] TMP_Text hudScoreText;     // "Score: 120" at the top of the screen
    [SerializeField] TMP_Text finalScoreText;   // on the Game Over panel

    public int Score { get; private set; }

    // PlayerPrefs stores small values between sessions (in the browser it uses IndexedDB).
    public int Best => PlayerPrefs.GetInt("BestScore", 0);

    void Awake()
    {
        Instance = this;
        UpdateHud();
    }

    public void AddPoints(int amount)
    {
        Score += amount;
        UpdateHud();
    }

    // Called once when the run ends.
    public void SaveAndShowFinal()
    {
        if (Score > Best)
        {
            PlayerPrefs.SetInt("BestScore", Score);
            PlayerPrefs.Save();
        }
        if (finalScoreText != null)
            finalScoreText.text = $"Score: {Score}\nBest: {Best}";
    }

    void UpdateHud()
    {
        if (hudScoreText != null) hudScoreText.text = $"Score: {Score}";
    }
}
