using UnityEngine;

public class PlayerData : ScriptableObject
{
    [SerializeField] private string[] m_equippedAbilities;
    public string[] equippedAbilities { get { return m_equippedAbilities; } }
}

