using System;
using UnityEngine;

public class BookBoss : BossController
{
    private enum BossPhase { Idle, First, Second, Third, Fourth, Fifth }
    private BossPhase m_bossPhase;

    [Header("Phase Change Threshold")]
    [SerializeField] private float[] m_phaseChangePoint = new float[4];

    private bool m_phaseTwoStart = false;

    protected override void Start()
    {
        base.Start();
        SetCurrentPhase(BossPhase.Idle);
    }

    private void SetCurrentPhase(BossPhase phase)
    {
        m_bossPhase = phase;

        switch (m_bossPhase)
        {
            case BossPhase.Idle:
                IdlePhase();
                break;
            case BossPhase.First:
                FirstPhase();
                break;
            case BossPhase.Second:
                SecondPhase();
                break;
            case BossPhase.Third:
                ThirdPhase();
                break;
            case BossPhase.Fourth:
                FourthPhase();
                break;
            case BossPhase.Fifth:
                FifthPhase();
                break;
        }
    }

    private void IdlePhase()
    {
        for (int i = 0; i < m_bossShooter.Length; i++)
        {
            if (m_bossShooter[i] != null)
            {
                m_bossShooter[i].SetActive(false);
            }
        }
    }

    private void FirstPhase()
    {
        Debug.Log("First phase");
        ActivateShooter(0);
    }

    private void SecondPhase()
    {
        Debug.Log("Second phase");
        ActivateShooter(1);
    }

    private void ThirdPhase()
    {
        Debug.Log("Third phase");
        ActivateShooter(2);
    }

    private void FourthPhase()
    {
        Debug.Log("Fourth phase");
        ActivateShooter(3);
    }

    private void FifthPhase()
    {
        Debug.Log("Fifth phase");
        ActivateShooter(4);
    }

    protected override void FightingBehavior()
    {
        if(m_phaseTwoStart == false)
        {
            SetCurrentPhase(BossPhase.First);
        }
        else
        {
            SetCurrentPhase(BossPhase.Second);
        }
    }

    protected override void DeadBehavior()
    {
        base.DeadBehavior();
    }

    protected override void UpdateHealth(int value)
    {
        base.UpdateHealth(value);

        if (m_currentHealthRatio <= m_phaseChangePoint[0] && m_currentHealthRatio > m_phaseChangePoint[1] && m_phaseTwoStart == false)
        {
            // Plays the second part of the tutorial before phase 2 begins
            DialoguePartTwo();
            m_phaseTwoStart = true;
            PhaseChangeBehavior();
        }

        else if (m_currentHealthRatio <= m_phaseChangePoint[1] && m_currentHealthRatio > m_phaseChangePoint[2])
        {
            if(m_bossPhase != BossPhase.Third)
            {
                PhaseChangeBehavior();
                SetCurrentPhase(BossPhase.Third);
            }
        }

        else if (m_currentHealthRatio <= m_phaseChangePoint[2] && m_currentHealthRatio > m_phaseChangePoint[3])
        {
            if (m_bossPhase != BossPhase.Fourth)
            {
                PhaseChangeBehavior();
                SetCurrentPhase(BossPhase.Fourth);
            }
        }

        else if (m_currentHealthRatio <= m_phaseChangePoint[3] && m_currentHealthRatio > 0)
        {
            if (m_bossPhase != BossPhase.Fifth)
            {
                PhaseChangeBehavior();
                SetCurrentPhase(BossPhase.Fifth);
            }
        }

        else if (m_currentHealthRatio <= 0)
        {
            SetCurrentPhase(BossPhase.Idle);
        }
    }

    // Allows this child class to invoke the event
    protected override void DialoguePartTwo()
    {
        base.DialoguePartTwo();
        SetCurrentPhase(BossPhase.Idle);
    }
}
