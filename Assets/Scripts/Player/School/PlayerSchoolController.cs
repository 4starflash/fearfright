using System;
using UnityEngine;

public enum PlayerSchoolState { Idle, Moving, Talking }

public class PlayerSchoolController : MonoBehaviour
{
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
    private bool m_canTalk;

    private int m_speakingNpcID;
    private bool m_touchingEnter;
    private bool m_touchingExit;

    private void Awake()
    {
        m_toEnter.SetActive(false);
        m_toTalk.SetActive(false);
    }
    private void Start()
    {
        SetCurrentState(PlayerSchoolState.Idle);
        m_touchingEnter = false;
        m_touchingExit = false;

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
        if (m_playerData.currentState != PlayerSchoolState.Talking)
        {
            m_movementInput.x = Input.GetAxisRaw("Horizontal");
            m_movementInput.y = Input.GetAxisRaw("Vertical");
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
                if (m_canTalk)
                {
                    SetCurrentState(PlayerSchoolState.Talking);
                    Locator.Instance.DialogueActivator.ActivateDialogue(m_speakingNpcID);
                    m_canTalk = false;
                    m_toTalk.SetActive(false);
                }

                else if (m_touchingEnter)
                {
                    Locator.Instance.PlayerRespawner.StorePlayerPos(transform.position); //player will respawn at this point when they leave entered room
                    Locator.Instance.PlayerRespawner.SetCurrentState(RespawnerState.Entering);
                    Locator.Instance.SceneChanger.LoadSceneByName(m_playerData.currentDoorScene);
                    m_touchingEnter = false;
                    m_toEnter.SetActive(false);
                }

                else if (m_touchingExit)
                {
                    Locator.Instance.PlayerRespawner.SetCurrentState(RespawnerState.Exiting);
                    Locator.Instance.SceneChanger.LoadSceneByName(m_playerData.currentDoorScene);
                    m_touchingExit = false;
                    m_toExit.SetActive(false);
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

    private void SetCurrentState(PlayerSchoolState state)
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
        }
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
            m_canTalk = true;
            m_toTalk.SetActive(true);

            if (collider.TryGetComponent<NpcController>(out NpcController npcController))
            {
                m_speakingNpcID = npcController.m_npcData.npcID;
            }
        }

        else if (collider.gameObject.CompareTag("EnterDoor"))
        {
            m_touchingEnter = true;
            m_toEnter.SetActive(true);
        }

        else if (collider.gameObject.CompareTag("ExitDoor"))
        {
            m_touchingExit = true;
            m_toExit.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Npc"))
        {
            m_canTalk = false;
            m_toTalk.SetActive(false);
        }

        else if (collider.gameObject.CompareTag("EnterDoor"))
        {
            m_touchingEnter = false;
            m_toEnter.SetActive(false);
        }

        else if (collider.gameObject.CompareTag("ExitDoor"))
        {
            m_touchingExit = false;
            m_toExit.SetActive(false);
        }
    }

    // gets the scene corresponding to the door within range
    private void GetDoorSceneName(string doorName)
    {
        m_playerData.currentDoorScene = doorName;
    }
}
