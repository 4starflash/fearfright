using UnityEngine;

[CreateAssetMenu(fileName = "PlayerBattleData", menuName = "Scriptable Objects/PlayerBattleData")]
public class PlayerBattleData : PlayerData
{
    [Header("Health")]
    [SerializeField] private float m_maxHealth;
    public float maxHealth { get { return m_maxHealth; } }
    [ReadOnly][SerializeField] private float m_currentHealth;
    public float currentHealth { get => m_currentHealth; set => m_currentHealth = value; }

    [Header("Energy")]
    [SerializeField] private float m_maxEnergy;
    public float maxEnergy { get { return m_maxEnergy; } }
    [ReadOnly][SerializeField] private float m_currentEnergy;
    public float currentEnergy { get => m_currentEnergy; set => m_currentEnergy = value; }

    [Header("God Energy")]
    [SerializeField] private float m_maxGodEnergy;
    public float maxGodEnergy { get { return m_maxGodEnergy; } }

    [ReadOnly][SerializeField] private float m_currentGodEnergy;
    public float currentGodEnergy { get => m_currentGodEnergy; set => m_currentGodEnergy = value; }

    [Header("Speed")]
    [SerializeField] private float m_playerSpeed;
    public float playerSpeed { get { return m_playerSpeed; } }

    [Header("State")]
    [ReadOnly][SerializeField] private PlayerState m_currentState;
    public PlayerState currentState { get { return m_currentState; } set { m_currentState = value; } }

}