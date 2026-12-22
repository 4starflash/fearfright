using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NpcData", menuName = "Scriptable Objects/NpcData")]
public class NpcData : ScriptableObject
{
    [SerializeField] private int m_npcID;
    public int npcID { get { return m_npcID; } }

    [ReadOnly][SerializeField] private NpcState m_currentState;
    public NpcState currentState { get { return m_currentState; } set { m_currentState = value; } }

}