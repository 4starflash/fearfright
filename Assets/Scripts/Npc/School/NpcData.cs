using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PlayerSchoolData", menuName = "Scriptable Objects/PlayerSchoolData")]
public class NpcData : ScriptableObject
{
    [ReadOnly][SerializeField] private NpcState m_currentState;
    public NpcState currentState { get { return m_currentState; } set { m_currentState = value; } }

}