using System.Collections;
using UnityEngine;

public class BossDetatchedShooter : MonoBehaviour
{
    [Header("Bullet Details")]
    [SerializeField] private GameObject m_bulletPrefab;
    [SerializeField] private Vector2[] m_spawnPositions;

    [Header("Shooter Details")]
    [SerializeField] private float m_delayCycle = 1f;
    [SerializeField] private float m_delayPerShot = .2f;
    [SerializeField] private bool m_shootOnce;

    private bool m_shotAlready = false;
    private float m_timer = 0f;

    private void Start()
    {
        m_shotAlready = false;
    }

    private void FixedUpdate()
    {
        m_timer += Time.deltaTime;

        if (m_timer >= m_delayCycle)
        {
            if (m_shootOnce == true)
            {
                if (m_shotAlready == false)
                {
                    Shoot();
                }

            }

            if (m_shootOnce == false)
            {
                Shoot();
            }

            m_timer = 0;
        }
    }

    private void Shoot()
    {
        StartCoroutine(SpawnObjects());
    }

    private IEnumerator SpawnObjects()
    {
        for (int i = 0; i < m_spawnPositions.Length; i++)
        {
            Instantiate(m_bulletPrefab, m_spawnPositions[i], Quaternion.identity);
            yield return new WaitForSeconds(m_delayPerShot);
        }

        m_shotAlready = true;
    }

}
