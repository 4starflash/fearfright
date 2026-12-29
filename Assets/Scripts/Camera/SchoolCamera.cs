using UnityEngine;
using static UnityEngine.GraphicsBuffer;
public class SchoolCamera : MonoBehaviour
{
    [SerializeField] private GameObject m_player;
    [SerializeField] private float m_offset;
    [SerializeField] private float m_smoothTime = 0.2f; // adjusts camera snappiness
    private Vector3 m_currentVelocity = Vector3.zero;

    [SerializeField] private BoxCollider2D m_mapBounds;
    private Camera m_cam;
    private float m_camHalfWidth;
    private Vector3 m_minBounds;
    private Vector3 m_maxBounds;


    private void Start()
    {
        m_cam = GetComponent<Camera>();
        if (m_player != null && m_offset == 0)
        {
            m_offset = transform.position.x - m_player.transform.position.x;
        }

        m_camHalfWidth = m_camHalfWidth * m_cam.aspect;
        m_minBounds = m_mapBounds.bounds.min;
        m_maxBounds = m_mapBounds.bounds.max;
    }

    private void LateUpdate()
    {
        if (m_player == null) return;

        float targetX = Mathf.Clamp(m_player.transform.position.x + m_offset, m_minBounds.x, m_maxBounds.x);
        Vector3 targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref m_currentVelocity, m_smoothTime);
    }
    public void SetPlayerReference(GameObject playerObject)
    {
        m_player = playerObject;
    }
}