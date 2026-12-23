using UnityEngine;

public class HomingBullet : Bullet
{
    [Header("Homing Bullet Settings")]
    [SerializeField] private float m_startHoming;
    [SerializeField] private float m_endHoming;

    private Transform m_target;
    private Vector3 currentVelocity;

    private float m_homingTimer;

    private void Start()
    {
        m_target = PlayerLocator.Instance.PlayerBattleObject.transform;
    }

    // Bullets will home in on player between the specified start and end times
    protected override void FixedUpdate()
    {
        m_homingTimer += Time.deltaTime;
        if (m_homingTimer <= m_endHoming && m_homingTimer >= m_startHoming)
        {
            Movement();
        }

        if (m_homingTimer > m_endHoming)
        {
            m_rb.velocity = currentVelocity;
        }

    }

    private void Movement()
    {
        m_rb.velocity = (m_target.position - transform.position).normalized * m_bulletData.bulletSpeed;
        currentVelocity = m_rb.velocity;
    }
}
