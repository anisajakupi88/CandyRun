using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Controls the game flow: main menu, instructions, playing, pause and game over.
// Shows the right UI panel for each state and freezes time when the game is not running.
// The UI buttons call the public methods (set up in each button's OnClick list).
public class GameManager : MonoBehaviour
{
    public enum State { Menu, Playing, Paused, GameOver }

    [Header("UI panels")]
    [SerializeField] GameObject menuPanel;
    [SerializeField] GameObject instructionsPanel;
    [SerializeField] GameObject hudPanel;
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] GameObject menuQuitButton;     // hidden in the browser (see Quit)

    [Header("Gameplay")]
    [SerializeField] PlayerController player;
    [SerializeField] MouseClicker mouseClicker;
    [SerializeField] InputActionReference pauseAction;   // Player/Pause (Esc and P)

    public State Current { get; private set; }

    const string SkipMenuKey = "SkipMenu";   // remembers "Restart" across the scene reload

    void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        menuQuitButton.SetActive(false);     // a web page can't close its own browser tab
#endif
        // After "Restart" we skip the menu and start playing right away.
        bool skipMenu = PlayerPrefs.GetInt(SkipMenuKey, 0) == 1;
        PlayerPrefs.SetInt(SkipMenuKey, 0);
        SetState(skipMenu ? State.Playing : State.Menu);
    }

    void OnEnable()
    {
        pauseAction.action.performed += OnPausePressed;
        pauseAction.action.Enable();
    }

    void OnDisable() => pauseAction.action.performed -= OnPausePressed;

    void OnPausePressed(InputAction.CallbackContext _)
    {
        if (Current == State.Playing) SetState(State.Paused);
        else if (Current == State.Paused) SetState(State.Playing);
    }

    // ---------------- Called by UI buttons ----------------
    public void StartGame()        => SetState(State.Playing);
    public void Resume()           => SetState(State.Playing);
    public void OpenInstructions() { menuPanel.SetActive(false); instructionsPanel.SetActive(true); }
    public void CloseInstructions(){ instructionsPanel.SetActive(false); menuPanel.SetActive(true); }

    public void Restart()
    {
        PlayerPrefs.SetInt(SkipMenuKey, 1);   // start playing straight after the reload
        ReloadScene();
    }

    public void MainMenu() => ReloadScene();

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // stop Play mode in the editor
#elif UNITY_WEBGL
        MainMenu();                                        // in the browser: back to the menu
#else
        Application.Quit();                                // desktop builds: close the game
#endif
    }

    // ---------------- Called by PlayerCrash ----------------
    public void GameOver()
    {
        ScoreManager.Instance.SaveAndShowFinal();
        SetState(State.GameOver);
    }

    // ---------------- Internals ----------------
    void ReloadScene()
    {
        Time.timeScale = 1f;   // always unfreeze before loading, or the new scene starts frozen
        AudioListener.pause = false;   // also unpause the audio (it is global, it survives reloads)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void SetState(State s)
    {
        Current = s;

        menuPanel.SetActive(s == State.Menu);
        instructionsPanel.SetActive(false);
        hudPanel.SetActive(s == State.Playing || s == State.Paused);
        pausePanel.SetActive(s == State.Paused);
        gameOverPanel.SetActive(s == State.GameOver);

        // timeScale 0 freezes physics, animation and everything that uses Time.deltaTime.
        Time.timeScale = (s == State.Menu || s == State.Paused) ? 0f : 1f;

        // Only accept steering and mouse clicks while actually playing.
        bool playing = s == State.Playing;
        player.enabled = playing;
        mouseClicker.enabled = playing;

        // Sound: music while playing, everything paused in the pause menu.
        AudioListener.pause = s == State.Paused;
        if (AudioManager.Instance != null)
        {
            if (playing) AudioManager.Instance.PlayMusic();
            else if (s != State.Paused) AudioManager.Instance.StopMusic();
        }
    }
}
