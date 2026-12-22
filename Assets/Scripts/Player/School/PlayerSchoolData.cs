using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PlayerSchoolData", menuName = "Scriptable Objects/PlayerSchoolData")]
public class PlayerSchoolData : ScriptableObject
{
    [SerializeField] private float m_playerSpeed;
    public float playerSpeed { get { return m_playerSpeed; } }

    [SerializeField] private string[] m_equippedAbilities;
    public string[] equippedAbilities { get { return m_equippedAbilities; } }

    [ReadOnly][SerializeField] private PlayerSchoolState m_currentState;
    public PlayerSchoolState currentState { get { return m_currentState; } set { m_currentState = value; } }

}