using System;
using UnityEngine;

public enum BossState { Fighting, Talking, Dead}

public abstract class BossController : MonoBehaviour
{
    [Header("Boss Components")]
    [SerializeField] protected BossData m_bossData;
    [SerializeField] protected Animator m_anim;
    [SerializeField] protected Rigidbody2D m_rb;
    [SerializeField] private BossMagicRing m_magicRing;

    [Header("Boss References")]
    [SerializeField] protected Transform m_target;

    [Header("Boss Shooter")]
    [SerializeField] protected GameObject[] m_bossShooter;

    protected float m_currentHealthRatio;

    public static Action<float> OnHealthChange;
    public static Action<StageState> OnDialoguePartTwo;
    public static Action<StageState> OnBossDead;
    public static Action OnPhaseChange;

    protected virtual void Start()
    {
        SetCurrentState(BossState.Talking);
        m_bossData.currentHealth = m_bossData.maxHealth;

        int playerLayer = LayerMask.NameToLayer("Player");
        int enemyLayer = LayerMask.NameToLayer("Npc");

        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, true);
    }
    private void OnEnable()
    {
        StageManager.OnEnterDialogueBoss += SetCurrentState;
        StageManager.OnExitDialogueBoss += SetCurrentState;
    }

    private void OnDisable()
    {
        StageManager.OnEnterDialogueBoss -= SetCurrentState;
        StageManager.OnExitDialogueBoss -= SetCurrentState;
    }

    protected void SetCurrentState(BossState state)
    {
        m_bossData.currentState = state;

        switch (m_bossData.currentState)
        {
            case BossState.Fighting:
                FightingBehavior();
                break;
            case BossState.Dead:
                DeadBehavior();
                break;
        }
    }

    protected abstract void FightingBehavior();
    protected virtual void DeadBehavior()
    {
        PhaseChangeBehavior();
        OnBossDead?.Invoke(StageState.DialogueActive);
        GameManager.Instance.SetCurrentState(GameState.BookDefeated);
        Debug.Log("Boss is dead");
    }

    protected virtual void UpdateHealth(int value)
    {
        if (m_bossData.currentHealth - value < 0)
        {
            m_bossData.currentHealth = 0;
        }
        else
        {
            m_bossData.currentHealth -= value;
        }

        m_currentHealthRatio = m_bossData.currentHealth / m_bossData.maxHealth;
        OnHealthChange?.Invoke(m_currentHealthRatio);
        if (m_bossData.currentHealth <= 0 && m_bossData.currentState != BossState.Dead)
        {
            SetCurrentState(BossState.Dead);
        }
    }

    protected virtual void ActivateShooter(int targetIndex)
    {
        m_magicRing.StartAccelerate();

        for (int i = 0; i < m_bossShooter.Length; i++)
        {
            if (m_bossShooter[i] != null)
            {
                m_bossShooter[i].SetActive(i == targetIndex);
            }
        }
    }

    // Allows child classes to invoke the dialogue part two event
    protected virtual void DialoguePartTwo()
    {
        OnDialoguePartTwo?.Invoke(StageState.DialogueActive);
    }

    // ALlows child classes to invoke phase change event
    protected virtual void PhaseChangeBehavior()
    {
        OnPhaseChange?.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("PlayerBullet") || collider.gameObject.CompareTag("GOD"))
        {
            UpdateHealth(1);
        }

        else if (collider.gameObject.CompareTag("PlayerAbility"))
        {
            UpdateHealth(10);
        }
    }
}
