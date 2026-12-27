using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRespawner : MonoBehaviour
{
    [Header("Player Prefab")]
    [SerializeField] private GameObject m_player;

    [Header("Respawn Settings")]
    [SerializeField] private Transform m_respawnPoint;
    private GameObject m_currentInstance;

    [Header("Script References")]
    [SerializeField] private PlayerLocator m_locator;
    [SerializeField] private SchoolCamera m_schoolCam;

    private void Start()
    {
        RespawnPlayer();
    }

    private void RespawnPlayer()
    {
        if (m_currentInstance == null)
        {
            m_currentInstance = Instantiate(m_player, m_respawnPoint.position, Quaternion.identity);

            if (m_locator != null)
            {
                m_locator.SetPlayerReference(m_currentInstance);
            }

            if (m_schoolCam != null)
            {
                m_schoolCam.SetPlayerReference(m_currentInstance);
            }
        }
    }
}
