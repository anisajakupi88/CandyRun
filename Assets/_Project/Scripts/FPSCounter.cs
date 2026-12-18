using TMPro;
using UnityEngine;

// Shows the frames per second on screen, smoothed so the number doesn't flicker.
// Uses unscaled time, so it keeps working while the game is paused.
public class FPSCounter : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField, Range(0.01f, 1f)] float smoothing = 0.1f;   // lower = smoother

    float averageDelta = 1f / 60f;   // start with a sensible guess

    void Update()
    {
        // Exponential moving average of the time between frames.
        averageDelta = Mathf.Lerp(averageDelta, Time.unscaledDeltaTime, smoothing);
        label.text = $"{1f / Mathf.Max(averageDelta, 0.0001f):0} FPS";
    }
}
