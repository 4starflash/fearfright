using System;
using UnityEngine;

public enum PlayerSchoolState { Idle, Moving, Talking }

public class PlayerSchoolController : MonoBehaviour
{
    [Header("Player Components")]
    [SerializeField] private PlayerSchoolData m_playerData;
    [SerializeField] private Rigidbody2D m_rb;
    [SerializeField] private Animator m_anim;

    private Vector2 m_movementInput;
    private bool m_flipped;
    private bool m_canTalk;

    private int m_speakingNpcID;

    private void Start()
    {
        SetCurrentState(PlayerSchoolState.Idle);
    }

    private void OnEnable()
    {
        DialogueController.OnEndDialogue += SetCurrentState;
    }

    private void OnDisable()
    {
        DialogueController.OnEndDialogue -= SetCurrentState;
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

            if(m_canTalk == true)
            {
                if (Input.GetKeyDown(KeyCode.Z))
                {
                    SetCurrentState(PlayerSchoolState.Talking);
                    Locator.Instance.DialogueActivator.ActivateDialogue(m_speakingNpcID);
                    m_canTalk = false;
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
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Npc"))
        {
            m_canTalk = true;

            if (collider.TryGetComponent<NpcController>(out NpcController npcController))
            {
                m_speakingNpcID = npcController.m_npcData.npcID;
            }
        }

        if (collider.gameObject.CompareTag("ForwardDoor"))
        {
            Locator.Instance.SceneChanger.LoadNextScene();
        }
        else if (collider.gameObject.CompareTag("BackwardDoor"))
        {
            Locator.Instance.SceneChanger.LoadPreviousScene();
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Npc"))
        {
            m_canTalk = false;
        }
    }
}
