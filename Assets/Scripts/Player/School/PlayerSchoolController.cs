using System;
using UnityEngine;

public enum PlayerSchoolState { Idle, Moving, Talking, InCutscene }

public class PlayerSchoolController : MonoBehaviour
{
    private enum PlayerSchoolStatus { Nothing, CanTalk, CanCutscene, CanEnter, CanExit }
    private PlayerSchoolStatus m_currentStatus;

    [Header("Player Components")]
    [SerializeField] private PlayerSchoolData m_playerData;
    [SerializeField] private Rigidbody2D m_rb;
    [SerializeField] private Animator m_anim;

    [Header("Player Interact UI")]
    [SerializeField] private GameObject m_toEnter;
    [SerializeField] private GameObject m_toExit;
    [SerializeField] private GameObject m_toTalk;

    private Vector2 m_movementInput;
    private bool m_flipped;

    private int m_speakingNpcID;

    private void Awake()
    {
        m_toEnter.SetActive(false);
        m_toTalk.SetActive(false);
    }
    private void Start()
    {
        SetCurrentState(PlayerSchoolState.Idle);
        SetCurrentStatus(PlayerSchoolStatus.Nothing);

        int playerLayer = LayerMask.NameToLayer("Player");
        int npcLayer = LayerMask.NameToLayer("Npc");
        Physics2D.IgnoreLayerCollision(playerLayer, npcLayer, true);
    }

    private void OnEnable()
    {
        DialogueController.OnEndDialogue += SetCurrentState;
        DoorController.OnContact += GetDoorSceneName;
    }

    private void OnDisable()
    {
        DialogueController.OnEndDialogue -= SetCurrentState;
        DoorController.OnContact -= GetDoorSceneName;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        if (m_playerData.currentState == PlayerSchoolState.InCutscene)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Locator.Instance.CutsceneController.EndCutscene();
                SetCurrentState(PlayerSchoolState.Idle);
            }
        }

        if (m_playerData.currentState != PlayerSchoolState.Talking && m_playerData.currentState != PlayerSchoolState.InCutscene)
        {
            m_movementInput.x = Input.GetAxisRaw("Horizontal");
            m_movementInput = m_movementInput.normalized;

            if (m_rb.velocity != Vector2.zero)
            {
                SetCurrentState(PlayerSchoolState.Moving);
            }
            else if (m_rb.velocity == Vector2.zero)
            {
                SetCurrentState(PlayerSchoolState.Idle);
            }

            // Flip player when turning
            if (m_movementInput.x > 0 && m_flipped)
            {
                FlipPlayer();
            }
            else if (m_movementInput.x < 0 && !m_flipped)
            {
                FlipPlayer();
            }

            if (Input.GetKeyDown(KeyCode.Z))
            {
                switch (m_currentStatus)
                {
                    case PlayerSchoolStatus.CanTalk:
                        SetCurrentState(PlayerSchoolState.Talking);
                        Locator.Instance.DialogueActivator.ActivateDialogue(m_speakingNpcID);
                        SetCurrentStatus(PlayerSchoolStatus.Nothing);
                        m_toTalk.SetActive(false);
                        break;

                    case PlayerSchoolStatus.CanCutscene:
                        SetCurrentState(PlayerSchoolState.InCutscene);
                        Locator.Instance.CutsceneController.StartCutscene();
                        SetCurrentStatus(PlayerSchoolStatus.Nothing);
                        m_toTalk.SetActive(false);
                        break;

                    case PlayerSchoolStatus.CanEnter:
                        Locator.Instance.PlayerRespawner.StorePlayerPos(transform.position); //player will respawn at this point when they leave entered room
                        Locator.Instance.PlayerRespawner.SetCurrentState(RespawnerState.Entering);
                        Locator.Instance.SceneChanger.LoadSceneByName(m_playerData.currentDoorScene);
                        SetCurrentStatus(PlayerSchoolStatus.Nothing);
                        m_toEnter.SetActive(false);
                        break;

                    case PlayerSchoolStatus.CanExit:
                        Locator.Instance.PlayerRespawner.SetCurrentState(RespawnerState.Exiting);
                        Locator.Instance.SceneChanger.LoadSceneByName(m_playerData.currentDoorScene);
                        SetCurrentStatus(PlayerSchoolStatus.Nothing);
                        m_toExit.SetActive(false);
                        break;
                }

            }
        }
    }

    private void FixedUpdate()
    {
        if (m_playerData.currentState != PlayerSchoolState.Talking)
        {
            m_rb.velocity = new Vector2(m_movementInput.x * m_playerData.playerSpeed, m_movementInput.y * m_playerData.playerSpeed);
        }
    }

    public void SetCurrentState(PlayerSchoolState state)
    {
        m_playerData.currentState = state;

        switch (m_playerData.currentState)
        {
            case PlayerSchoolState.Idle:
                m_anim.SetBool("move", false);
                break;
            case PlayerSchoolState.Moving:
                m_anim.SetBool("move", true);
                break;
            case PlayerSchoolState.Talking:
                m_anim.SetBool("move", false);
                break;
            case PlayerSchoolState.InCutscene:
                m_anim.SetBool("move", false);
                break;
        }
    }

    private void SetCurrentStatus(PlayerSchoolStatus status)
    {
        m_currentStatus = status;
    }

    private void FlipPlayer()
    {
        m_flipped = !m_flipped;

        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;

        //flip interact UI
        Vector3 enterUIScale = m_toEnter.transform.localScale;
        enterUIScale.x *= -1;
        m_toEnter.transform.localScale = enterUIScale;

        Vector3 exitUIScale = m_toExit.transform.localScale;
        exitUIScale.x *= -1;
        m_toExit.transform.localScale = exitUIScale;

        Vector3 talkUIScale = m_toTalk.transform.localScale;
        talkUIScale.x *= -1;
        m_toTalk.transform.localScale = talkUIScale;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Npc"))
        {
            SetCurrentStatus(PlayerSchoolStatus.CanTalk);
            m_toTalk.SetActive(true);

            if (collider.TryGetComponent<NpcController>(out NpcController npcController))
            {
                m_speakingNpcID = npcController.m_npcData.npcID;
            }
        }

        else if (collider.gameObject.CompareTag("CutsceneNpc"))
        {
            SetCurrentStatus(PlayerSchoolStatus.CanCutscene);
            m_toTalk.SetActive(true);
        }

        else if (collider.gameObject.CompareTag("EnterDoor"))
        {
            SetCurrentStatus(PlayerSchoolStatus.CanEnter);
            m_toEnter.SetActive(true);
        }

        else if (collider.gameObject.CompareTag("ExitDoor"))
        {
            SetCurrentStatus(PlayerSchoolStatus.CanExit);
            m_toExit.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Npc"))
        {
            SetCurrentStatus(PlayerSchoolStatus.Nothing);
            m_toTalk.SetActive(false);
        }

        else if (collider.gameObject.CompareTag("CutsceneNpc"))
        {
            SetCurrentStatus(PlayerSchoolStatus.Nothing);
            m_toTalk.SetActive(false);
        }

        else if (collider.gameObject.CompareTag("EnterDoor"))
        {
            SetCurrentStatus(PlayerSchoolStatus.Nothing);
            m_toEnter.SetActive(false);
        }

        else if (collider.gameObject.CompareTag("ExitDoor"))
        {
            SetCurrentStatus(PlayerSchoolStatus.Nothing);
            m_toExit.SetActive(false);
        }
    }

    // gets the scene corresponding to the door within range
    private void GetDoorSceneName(string doorName)
    {
        m_playerData.currentDoorScene = doorName;
    }
}
