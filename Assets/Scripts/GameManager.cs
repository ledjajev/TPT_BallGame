using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { Playing, Paused, LevelComplete, GameOver }

    public GameState CurrentState { get; private set; } = GameState.Playing;
    public int CurrentLevel { get; private set; } = 1;
    public int CoinsCollected { get; private set; }
    public int CoinsTotal { get; private set; }

    public event Action<GameState> OnStateChanged;
    public event Action<int, int> OnCoinsChanged;

    const string LevelKey = "BallGame_CurrentLevel";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Resume from the last unfinished level on fresh app start.
        CurrentLevel = PlayerPrefs.GetInt(LevelKey, 1);
    }

    public void InitLevel(int totalCoins)
    {
        CoinsTotal    = totalCoins;
        CoinsCollected = 0;
        CurrentState  = GameState.Playing;
        Time.timeScale = 1f;
        OnCoinsChanged?.Invoke(CoinsCollected, CoinsTotal);
    }

    public void CollectCoin()
    {
        if (CurrentState != GameState.Playing) return;
        CoinsCollected++;
        OnCoinsChanged?.Invoke(CoinsCollected, CoinsTotal);
    }

    public void TriggerGameOver()
    {
        if (CurrentState != GameState.Playing) return;
        ChangeState(GameState.GameOver);
    }

    public void TogglePause()
    {
        if (CurrentState == GameState.Playing) ChangeState(GameState.Paused);
        else if (CurrentState == GameState.Paused) ChangeState(GameState.Playing);
    }

    public void ChangeState(GameState newState)
    {
        CurrentState   = newState;
        Time.timeScale = newState == GameState.Paused ? 0f : 1f;
        OnStateChanged?.Invoke(newState);
    }

    public void NextLevel()
    {
        CurrentLevel++;
        Save();
        LoadScene();
    }

    public void RestartLevel()
    {
        LoadScene();
    }

    // Wipe saved progress and return to level 1.
    public void RestartGame()
    {
        CurrentLevel = 1;
        Save();
        LoadScene();
    }

    void Save()
    {
        PlayerPrefs.SetInt(LevelKey, CurrentLevel);
        PlayerPrefs.Save();
    }

    void LoadScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame() => Application.Quit();
}
