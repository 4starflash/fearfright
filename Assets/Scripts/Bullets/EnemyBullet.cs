using UnityEngine;
using System;
using System.Collections;

public class EnemyBullet : Bullet
{
    [Header("Negative for down/left movement")]
    [SerializeField] private float m_positiveOrNegative = 1f;

    [Header("False for horizontal movement")]
    [SerializeField] private bool m_verticalMovement = true;

    protected override void FixedUpdate()
    {
        if (!m_constantSpeed)
        {
            if(m_verticalMovement == true)
            {
                m_rb.AddForce(transform.up * m_bulletSpeed * m_positiveOrNegative);
            }
            else if (m_verticalMovement == false)
            {
                m_rb.AddForce(transform.right * m_bulletSpeed * m_positiveOrNegative);
            }
        }
        else
        {
            if (m_verticalMovement == true)
            {
                m_rb.velocity = transform.up * m_bulletSpeed * m_positiveOrNegative;
            }
            else if (m_verticalMovement == false)
            {
                m_rb.velocity = transform.right * m_bulletSpeed * m_positiveOrNegative;
            }
        }
    }

    protected override void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Border") || collider.gameObject.CompareTag("Player") || collider.gameObject.CompareTag("PlayerAbility") || collider.gameObject.CompareTag("GOD"))
        {
            DestroyBullet();
        }
    }
}
