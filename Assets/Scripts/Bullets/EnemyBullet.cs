using UnityEngine;
using System;

public class EnemyBullet : Bullet
{
    [Header("-1 for down")]
    [SerializeField] private float m_upOrDown = 1f;
    protected override void FixedUpdate()
    {
        if (!m_constantSpeed)
        {
            m_rb.AddForce(transform.up * m_bulletData.bulletSpeed * m_upOrDown);
        }
        else
        {
            m_rb.velocity = transform.up * m_bulletData.bulletSpeed * m_upOrDown;
        }
    }

    protected override void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Border") || collider.gameObject.CompareTag("Player") || collider.gameObject.CompareTag("PlayerAbility"))
        {
            DestroyBullet();
        }
    }
}
