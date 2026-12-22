using System.Collections;
using UnityEngine;

public class BossDetatchedShooter : MonoBehaviour
{
    [Header("Bullet Details")]
    [SerializeField] private GameObject m_bulletPrefab;
    [SerializeField] private Vector2[] m_spawnPositions;

    [Header("Shooter Details")]
    [SerializeField] private float m_spawnTime, m_spawnCountdown;
    [SerializeField] private float m_delayShoot = .2f;
    [SerializeField] private bool m_shootOnce;

    private bool m_shotAlready = false;
    private float m_timer = 0f;

    private void Start()
    {
        m_spawnCountdown = m_spawnTime;
        m_shotAlready = false;
    }

    private void FixedUpdate()
    {
        m_timer += Time.deltaTime;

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

    private void Shoot()
    {
        StartCoroutine(SpawnObjects());
    }

    private IEnumerator SpawnObjects()
    {
        for (int i = 0; i < m_spawnPositions.Length; i++)
        {
            Instantiate(m_bulletPrefab, m_spawnPositions[i], Quaternion.identity);
            yield return new WaitForSeconds(m_delayShoot);
        }

        m_shotAlready = true;
    }

}
