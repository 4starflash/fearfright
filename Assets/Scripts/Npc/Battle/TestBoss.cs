using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
public class TestBoss : BossController
{
    private enum BossPhase { First, Second, Third }
    private BossPhase m_bossPhase;

    [Header("Phase Change Threshold")]
    [SerializeField] private float[] m_phaseChangePoint = new float[2];

    protected override void Start()
    {
        base.Start();
        SetCurrentPhase(BossPhase.First);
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

    protected override void AliveBehavior()
    {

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

        else if (m_currentHealthRatio <= m_phaseChangePoint[1])
        {
            SetCurrentPhase(BossPhase.Third);
        }
    }
}
