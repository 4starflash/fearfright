using UnityEngine;
using System;

public class EnemyBullet : Bullet
{
    protected override void FixedUpdate()
    {
        if (!m_constantSpeed)
        {
            m_rb.AddForce(transform.up * m_bulletData.bulletSpeed);
        }
        else
        {
            m_rb.velocity = transform.up * m_bulletData.bulletSpeed;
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
