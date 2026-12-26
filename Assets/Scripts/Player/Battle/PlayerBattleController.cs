using System;
using System.Collections;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public enum PlayerState { Idle, Moving, Talking, Dead }

public class PlayerBattleController : MonoBehaviour
{
    [Header("Player Components")]
    [SerializeField] private PlayerBattleData m_playerData;
    [SerializeField] private Rigidbody2D m_rb;
    [SerializeField] private Animator m_anim;
    [SerializeField] private SpriteRenderer m_spriteRenderer;

    [Header("Player Bullet")]
    [SerializeField] private GameObject m_Bullet;
    [SerializeField] private Transform m_firepoint;
    private float m_timer;
    [SerializeField] private float m_firingRate = 0.2f;

    [Header("Iframes Setting")]
    [SerializeField] private float m_iframesDuration = 3;
    [SerializeField] private int m_numberOfFlashes = 4;

    private Vector2 m_movementInput;
    private bool m_flipped;
    private bool m_canTakeDamage = true;

    public static Action<float> OnHealthChange;

    private void Awake()
    {
        SetCurrentState(PlayerState.Idle);
    }

    private void Start()
    {
        m_playerData.currentHealth = m_playerData.maxHealth;
        m_playerData.currentEnergy = m_playerData.maxEnergy;
        m_canTakeDamage = true;
    }

    private void OnEnable()
    {
        StageManager.OnEnterDialogue += SetCurrentState;
        StageManager.OnExitDialogue += SetCurrentState;
    }

    private void OnDisable()
    {
        StageManager.OnEnterDialogue -= SetCurrentState;
        StageManager.OnExitDialogue -= SetCurrentState;
    }

    private void Update()
    {
        if (m_playerData.currentState != PlayerState.Dead)
        {
            m_movementInput.x = Input.GetAxisRaw("Horizontal");
            m_movementInput.y = Input.GetAxisRaw("Vertical");
            m_movementInput = m_movementInput.normalized;

            // Flip player when turning
            if (m_movementInput.x > 0 && m_flipped)
            {
                //FlipPlayer();
            }
            else if (m_movementInput.x < 0 && !m_flipped)
            {
                //FlipPlayer();
            }

            // Z to shoot bullets
            m_timer += Time.deltaTime;

            if(m_playerData.currentState != PlayerState.Talking)
            {
                if (m_rb.velocity != Vector2.zero)
                {
                    SetCurrentState(PlayerState.Moving);
                }
                else if (m_rb.velocity == Vector2.zero)
                {
                    SetCurrentState(PlayerState.Idle);
                }

                if (Input.GetKey(KeyCode.Z))
                {
                    if (m_timer >= m_firingRate)
                    {
                        Shoot();
                        m_timer = 0;
                    }
                }
            }  
        }
    }

    private void FixedUpdate()
    {
        if (m_playerData.currentState != PlayerState.Dead)
        {
            m_rb.velocity = new Vector2(m_movementInput.x * m_playerData.playerSpeed, m_movementInput.y * m_playerData.playerSpeed);
        }
    }

    private void SetCurrentState(PlayerState state)
    {
        m_playerData.currentState = state;

        switch (m_playerData.currentState)
        {
            case PlayerState.Idle:
                m_anim.SetBool("move", false);
                break;
            case PlayerState.Moving:
                m_anim.SetBool("move", true);
                break;
            case PlayerState.Talking:
                Debug.Log("is talking");
                break;
            case PlayerState.Dead:
                PlayerDeath();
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

    private void Shoot()
    {
        GameObject bullet = Instantiate(m_Bullet, m_firepoint.position, Quaternion.identity);
    }

    private void UpdateHealth(int value)
    {
        if (m_playerData.currentHealth - value < 0)
        {
            m_playerData.currentHealth = 0;
        }
        else
        {
            m_playerData.currentHealth -= value;
        }

        float currentRatio = m_playerData.currentHealth / m_playerData.maxHealth;
        OnHealthChange?.Invoke(currentRatio);

        if (m_playerData.currentHealth == 0)
        {
            SetCurrentState(PlayerState.Dead);
        }
    }

    private void PlayerDeath()
    {
        m_anim.SetBool("dead", true);
        m_anim.SetBool("move", false);
        m_rb.velocity = Vector2.zero;
    }

    //player cannot take more damage for the specified duration upon taking damage
    private IEnumerator Invulnerability()
    {
        m_canTakeDamage = false;
        for (int i = 0; i < m_numberOfFlashes; i++)
        {
            m_spriteRenderer.color = new Color(1, 0, 0, 0.5f);
            yield return new WaitForSeconds(m_iframesDuration / (m_numberOfFlashes * 2));
            m_spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(m_iframesDuration / (m_numberOfFlashes * 2));
        }
        m_canTakeDamage = true;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("DamageSource"))
        {
            if (m_canTakeDamage)
            {
                UpdateHealth(10);
                StartCoroutine(Invulnerability());
            }
        }
    }
}
