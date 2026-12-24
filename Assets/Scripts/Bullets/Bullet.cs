using UnityEngine;
using System;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Components")]
    [SerializeField] protected Rigidbody2D m_rb;

    [Header("Bullet Settings")]
    [SerializeField] protected bool m_constantSpeed;
    [SerializeField] protected float m_bulletSpeed;
    [SerializeField] protected float m_bulletDuration;

    private float m_timer;

    private void Update()
    {
        m_timer += Time.deltaTime;
        if (m_timer >= m_bulletDuration)
        {
            DestroyBullet();
        }
    }

    protected virtual void FixedUpdate()
    {
        
    }

    protected virtual void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Border") || collider.gameObject.CompareTag("Player") || collider.gameObject.CompareTag("PlayerAbility"))
        {
            DestroyBullet();
        }
    }


    public void DestroyBullet()
    {
        Destroy(gameObject);
    }

}
