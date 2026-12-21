using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PlayerBattleData", menuName = "Scriptable Objects/PlayerBattleData")]
public class PlayerBattleData : ScriptableObject
{
    [SerializeField] private float m_maxHealth;
    public float maxHealth { get { return m_maxHealth; } }
    [ReadOnly][SerializeField] private float m_currentHealth;
    public float currentHealth { get => m_currentHealth; set => m_currentHealth = value; }

    [SerializeField] private float m_maxEnergy;
    public float maxEnergy { get { return m_maxEnergy; } }
    [ReadOnly][SerializeField] private float m_currentEnergy;
    public float currentEnergy { get => m_currentEnergy; set => m_currentEnergy = value; }

    [SerializeField] private float m_playerSpeed;
    public float playerSpeed { get { return m_playerSpeed; } }

    [SerializeField] private string[] m_equippedAbilities;
    public string[] equippedAbilities { get { return m_equippedAbilities; } }

    [ReadOnly][SerializeField] private PlayerState m_currentState;
    public PlayerState currentState { get { return m_currentState; } set { m_currentState = value; } }

}