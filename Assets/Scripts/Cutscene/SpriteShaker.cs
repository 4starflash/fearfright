using System.Collections;
using UnityEngine;

public class SpriteShaker : MonoBehaviour
{
    [SerializeField] private float m_duration = 0.2f;
    [SerializeField] private float m_magnitude = 0.2f;
    [SerializeField] private float m_startShake;
    private Vector3 m_originalPosition;
    private float m_timer;
    private bool m_canShake;

    private void Start()
    {
        m_canShake = true;
    }

    private void Update()
    {
        m_timer += Time.deltaTime;
        if(m_timer >= m_startShake && m_canShake)
        {
            StartCoroutine(Shake());
            m_canShake = false;
        }
    }

    private IEnumerator Shake()
    {
        m_originalPosition = transform.localPosition;
        float timePassed = 0f;

        while (timePassed < m_duration)
        {
            Vector2 offset = Random.insideUnitCircle * m_magnitude;
            transform.localPosition = new Vector3(m_originalPosition.x + offset.x, m_originalPosition.y + offset.y, m_originalPosition.z);

            timePassed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = m_originalPosition;
    }
}
