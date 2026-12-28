using UnityEngine;

[CreateAssetMenu(fileName = "RespawnerData", menuName = "Scriptable Objects/RespawnerData")]
public class RespawnerData : ScriptableObject
{
    [ReadOnly][SerializeField] private RespawnerState m_currentState;
    public RespawnerState currentState { get { return m_currentState; } set { m_currentState = value; } }

    [ReadOnly][SerializeField] private Vector3 m_currentPlayerPos;
    public Vector3 currentPlayerPos { get => m_currentPlayerPos; set => m_currentPlayerPos = value; }

    [ReadOnly][SerializeField] private Vector3 m_preBossPlayerPos;
    public Vector3 preBossPlayerPos { get => m_preBossPlayerPos; set => m_preBossPlayerPos = value; }
}

