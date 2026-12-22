using System;
using UnityEngine;
public enum NpcState { Idle, Talking }

public class NpcController : MonoBehaviour
{
    [Header("Npc Components")]
    public NpcData m_npcData;
}
