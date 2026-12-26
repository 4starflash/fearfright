using UnityEngine;
using System;
using Unity.IO.LowLevel.Unsafe;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Components")]
    [SerializeField] protected Rigidbody2D m_rb;

    [Header("Bullet Settings")]
    [SerializeField] protected bool m_constantSpeed;
    [SerializeField] protected float m_bulletSpeed;
    [SerializeField] protected float m_bulletDuration;
    [SerializeField] protected bool m_isPlayerBullet;

    private float m_timer;
    private void OnEnable()
    {
        if (!m_isPlayerBullet)
        {
            BossController.OnPhaseChange += DestroyBullet;
        }
    }
    private void OnDisable()
    {
        if (!m_isPlayerBullet)
        {
            BossController.OnPhaseChange -= DestroyBullet;
        }
    }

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
