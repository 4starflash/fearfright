using System;
using System.Threading;
using UnityEngine;

public class PlayerGodAbility : MonoBehaviour
{
    [SerializeField] private PlayerBattleData m_playerData;
    [SerializeField] private GameObject m_godBullet;
    [SerializeField] private Transform m_firepoint;
    private float m_currentRatio;
    private float m_timer = 0f;
    private const float m_interval = 1f;

    public static Action<float> OnGodEnergyChange;

    private void Start()
    {
        m_playerData.currentGodEnergy = m_playerData.maxGodEnergy;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        m_timer += Time.deltaTime;

        while(m_timer > m_interval)
        {
            m_currentRatio = m_playerData.currentGodEnergy / m_playerData.maxGodEnergy;
            OnGodEnergyChange?.Invoke(m_currentRatio);
            m_timer -= m_interval;

            if (m_playerData.currentGodEnergy < m_playerData.maxGodEnergy)
            {
                m_playerData.currentGodEnergy += 1f;
            }
        }

        if (m_playerData.currentState == PlayerState.Combat && m_playerData.currentGodEnergy >= m_playerData.maxGodEnergy)
        {
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                FireGod();
            }
        }
    }
    private void UpdateGodEnergy(float value)
    {
        if (m_playerData.currentGodEnergy + value > m_playerData.maxGodEnergy)
        {
            m_playerData.currentGodEnergy = m_playerData.maxGodEnergy;
        }
        else
        {
            m_playerData.currentGodEnergy += value;
        }
    }

    private void FireGod()
    {
        UpdateGodEnergy(-m_playerData.maxGodEnergy);
        Instantiate(m_godBullet, m_firepoint.position, Quaternion.identity);
    }
}
