using UnityEngine;
using System;

public class EnemyBullet : Bullet
{
    [Header("Reflect Settings")]
    public bool reflected = false;
    [SerializeField] protected float m_rotationSpeed = 800f;

    protected override void FixedUpdate()
    {
        if (!reflected)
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

        if (reflected)
        {
            transform.Rotate(Vector3.forward * m_rotationSpeed * Time.deltaTime);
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
