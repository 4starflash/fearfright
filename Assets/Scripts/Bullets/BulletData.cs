using UnityEngine;
using System;

[CreateAssetMenu(fileName = "BulletData", menuName = "Scriptable Objects/BulletData")]
public class BulletData : ScriptableObject
{
    [SerializeField] private float m_bulletSpeed;
    public float bulletSpeed { get { return m_bulletSpeed; } }

    [SerializeField] private float m_bulletDuration;
    public float bulletDuration { get { return m_bulletDuration; } }
}
