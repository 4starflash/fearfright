using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMagicRing : MonoBehaviour
{
    [SerializeField] private GameObject m_outerRing;
    [SerializeField] private GameObject m_innerRing;
    [SerializeField] private float m_rotationSpeedOuter = 100f;
    [SerializeField] private float m_rotationSpeedInner = -100f;

    private void Update()
    {
        m_outerRing.transform.Rotate(Vector3.forward * m_rotationSpeedOuter * Time.deltaTime);
        m_innerRing.transform.Rotate(Vector3.forward * m_rotationSpeedInner * Time.deltaTime);
    }
}
