using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMagicRing : MonoBehaviour
{
    [SerializeField] private GameObject m_outerRing;
    [SerializeField] private GameObject m_innerRing;

    [SerializeField] private float m_normalSpeedOuter = 100f;
    [SerializeField] private float m_normalSpeedInner = -100f;
    [SerializeField] private float m_acceleratedSpeedOuter = 1000f;
    [SerializeField] private float m_acceleratedSpeedInner = -1000f;

    [SerializeField] private float m_accelerateDurtion;
    private bool m_accelerating;
    private bool m_canAccelerate;

    private void Start()
    {
        m_canAccelerate = true;
    }

    private void Update()
    {
        if (m_accelerating)
        {
            if (m_canAccelerate)
            {
                StartCoroutine(AccelerateSpin(m_accelerateDurtion));            
            }
        }

        else
        {
            m_outerRing.transform.Rotate(Vector3.forward * m_normalSpeedOuter * Time.deltaTime);
            m_innerRing.transform.Rotate(Vector3.forward * m_normalSpeedInner * Time.deltaTime);
        }
    }

    private IEnumerator AccelerateSpin(float seconds)
    {
        m_canAccelerate = false;
        float timePassed = 0f;

        while (timePassed < seconds)
        {
            m_outerRing.transform.Rotate(Vector3.forward * m_acceleratedSpeedOuter * Time.deltaTime);
            m_innerRing.transform.Rotate(Vector3.forward * m_acceleratedSpeedInner * Time.deltaTime);

            timePassed += Time.deltaTime;
            yield return null;
        }

        m_accelerating = false;
        m_canAccelerate = true;
    }

    public void StartAccelerate()
    {
        m_accelerating = true;
    }
}
