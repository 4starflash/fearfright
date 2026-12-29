using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameState { NoBossesDefeated, BookDefeated, WatchedDefeated, NeedleDefeated, SpiralDefeated, SpiderDefeated }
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

    public void SetCurrentState(GameState state)
    {
        m_gameStateData.currentState = state;
    }
}
