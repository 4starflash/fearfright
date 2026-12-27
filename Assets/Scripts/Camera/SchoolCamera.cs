using UnityEngine;
public class SchoolCamera : MonoBehaviour
{
    [SerializeField] private GameObject m_player;
    [SerializeField] private float m_offset;
    [SerializeField] private float m_smoothTime = 0.2f; // adjusts camera snappiness

    private Vector3 m_currentVelocity = Vector3.zero;

    private void Start()
    {
        if (m_player != null && m_offset == 0)
        {
            m_offset = transform.position.x - m_player.transform.position.x;
        }
    }
    private void LateUpdate()
    {
        if (m_player == null) return;

        float targetX = m_player.transform.position.x + m_offset;
        Vector3 targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref m_currentVelocity, m_smoothTime);
    }
    public void SetPlayerReference(GameObject playerObject)
    {
        m_player = playerObject;
    }
}