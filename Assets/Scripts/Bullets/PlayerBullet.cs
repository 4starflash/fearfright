using UnityEngine;
using System;

public class PlayerBullet : Bullet
{
    protected override void FixedUpdate()
    {
        if (!m_constantSpeed)
        {
            m_rb.AddForce(transform.up * m_bulletData.bulletDataClass.bulletSpeed);
        }
        else
        {
            m_rb.velocity = transform.up * m_bulletData.bulletDataClass.bulletSpeed;
        }
    }

    protected override void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Enemy"))
        {
            DestroyBullet();
        }
    }
}
