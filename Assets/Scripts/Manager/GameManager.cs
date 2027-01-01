using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameState { NoBossesDefeated, BookDefeated, WatchedDefeated, NeedleDefeated, SpiralDefeated, SpiderDefeated }
public enum GameStatus { Playing, Paused }
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameStateData m_gameStateData;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SetCurrentStatus(GameStatus.Playing);
    }

    public void SetCurrentState(GameState state)
    {
        m_gameStateData.currentState = state;
    }

    public void SetCurrentStatus(GameStatus status)
    {
        m_gameStateData.currentStatus = status;

        switch (m_gameStateData.currentStatus)
        {
            case GameStatus.Playing:
                ResumeGame();
                break;
            case GameStatus.Paused:
                PauseGame();
                break;
        }
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
    }
}
