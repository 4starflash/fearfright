using UnityEngine;

public enum RespawnerState { Entering, Exiting, EndingBattle }

public class PlayerRespawner : MonoBehaviour
{
    [SerializeField] private enum RespawnType { School, Battle }
    [SerializeField] private RespawnType m_respawnType;

    [Header("Player Prefab")]
    [SerializeField] private GameObject m_player;

    [Header("Respawn Settings")]
    [SerializeField] private Transform m_respawnPoint;
    private GameObject m_currentInstance;

    [Header("References")]
    [SerializeField] private RespawnerData m_respawnerData;
    [SerializeField] private PlayerLocator m_locator;
    [SerializeField] private SchoolCamera m_schoolCam;
    [SerializeField] private DialogueController m_dialogueController;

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
                m_currentInstance = Instantiate(m_player, m_respawnPoint.position, Quaternion.identity); //spawns player at respawn point
            }

            else if(m_respawnerData.currentState == RespawnerState.Exiting)
            {
                m_currentInstance = Instantiate(m_player, m_respawnerData.currentPlayerPos, Quaternion.identity); //spawns player at last recorded position in destination scene
            }

            else if (m_respawnerData.currentState == RespawnerState.EndingBattle)
            {
                m_currentInstance = Instantiate(m_player, m_respawnerData.preBossPlayerPos, Quaternion.identity);
            }

            SetReference();
        }
    }

    private void SetReference()
    {
        if (m_locator != null)
        {
            if(m_respawnType == RespawnType.Battle)
            {
                m_locator.SetPlayerBattleRef(m_currentInstance);
            }

            else
            {
                m_locator.SetPlayerSchoolRef(m_currentInstance);
            }
        }

        if (m_schoolCam != null)
        {
            m_schoolCam.SetPlayerReference(m_currentInstance);
        }

        if (m_dialogueController != null)
        {
            m_dialogueController.SetPlayerReference(m_currentInstance);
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

    public void StorePlayerPosBeforeBoss(Vector3 pos)
    {
        m_respawnerData.preBossPlayerPos = pos;
    }
}
