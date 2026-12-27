using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSchoolData", menuName = "Scriptable Objects/PlayerSchoolData")]
public class PlayerSchoolData : PlayerData
{
    [SerializeField] private float m_playerSpeed;
    public float playerSpeed { get { return m_playerSpeed; } }

    [ReadOnly][SerializeField] private string m_currentDoorScene;
    public string currentDoorScene { get => m_currentDoorScene; set => m_currentDoorScene = value; }

    [ReadOnly][SerializeField] private PlayerSchoolState m_currentState;
    public PlayerSchoolState currentState { get { return m_currentState; } set { m_currentState = value; } }
}