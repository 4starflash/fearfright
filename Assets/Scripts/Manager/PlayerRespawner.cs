using UnityEngine;

public enum RespawnerState { Entering, Exiting }

public class PlayerRespawner : MonoBehaviour
{
    [Header("Player Prefab")]
    [SerializeField] private GameObject m_player;

    [Header("Respawn Settings")]
    [SerializeField] private Transform m_respawnPoint;
    private GameObject m_currentInstance;

    [Header("References")]
    [SerializeField] private RespawnerData m_respawnerData;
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
            if(m_respawnerData.currentState == RespawnerState.Entering)
            {
                m_currentInstance = Instantiate(m_player, m_respawnPoint.position, Quaternion.identity);
            }

            else if(m_respawnerData.currentState == RespawnerState.Exiting)
            {
                m_currentInstance = Instantiate(m_player, m_respawnerData.currentPlayerPos, Quaternion.identity);
            }

            SetReference();
        }
    }

    private void SetReference()
    {
        if (m_locator != null)
        {
            m_locator.SetPlayerReference(m_currentInstance);
        }

        if (m_schoolCam != null)
        {
            m_schoolCam.SetPlayerReference(m_currentInstance);
        }
    }

    public void SetCurrentState(RespawnerState state)
    {
        m_respawnerData.currentState = state;
    }

    public void StorePlayerPos(Vector3 pos)
    {
        m_respawnerData.currentPlayerPos = pos;
    }
}
