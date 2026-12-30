using UnityEngine;

[CreateAssetMenu(fileName = "GameStateData", menuName = "Scriptable Objects/GameStateData")]
public class GameStateData : ScriptableObject
{
    [SerializeField] private GameState m_currentState;
    public GameState currentState { get { return m_currentState; } set { m_currentState = value; } }

    [SerializeField] private GameStatus m_currentStatus;
    public GameStatus currentStatus { get { return m_currentStatus; } set { m_currentStatus = value; } }
}
