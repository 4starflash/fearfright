using System;
using UnityEngine;

public class BookBoss : BossController
{
    private enum BossPhase { Idle, First, Second, Third, Fourth, Fifth }
    private BossPhase m_bossPhase;

    [Header("Phase Change Threshold")]
    [SerializeField] private float[] m_phaseChangePoint = new float[4];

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
        SetCurrentPhase(BossPhase.First);
    }

    protected override void DeadBehavior()
    {

    }

    protected override void UpdateHealth(int value)
    {
        base.UpdateHealth(value);

        if (m_currentHealthRatio <= m_phaseChangePoint[0] && m_currentHealthRatio > m_phaseChangePoint[1])
        {
            SetCurrentPhase(BossPhase.Second);
        }

        else if (m_currentHealthRatio <= m_phaseChangePoint[1] && m_currentHealthRatio > m_phaseChangePoint[2])
        {
            SetCurrentPhase(BossPhase.Third);
        }

        else if (m_currentHealthRatio <= m_phaseChangePoint[2] && m_currentHealthRatio > m_phaseChangePoint[3])
        {
            SetCurrentPhase(BossPhase.Fourth);
        }

        else if (m_currentHealthRatio <= m_phaseChangePoint[3])
        {
            SetCurrentPhase(BossPhase.Fifth);
        }
    }
}
