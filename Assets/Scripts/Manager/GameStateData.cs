using UnityEngine;

[CreateAssetMenu(fileName = "GameStateData", menuName = "Scriptable Objects/GameStateData")]
public class GameStateData : ScriptableObject
{
    [SerializeField] private GameState m_currentState;
    public GameState currentState { get { return m_currentState; } set { m_currentState = value; } }
}
