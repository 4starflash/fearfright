using UnityEngine;
public class ParallacEffect : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private GameObject m_cam;

    [Header("Parallax Setting")]
    [Range(0f, 1f)][SerializeField] private float m_parallaxEffect; // 1 = moves with camera, 0 = stationary

    [Header("Map Bounds")]
    [SerializeField] private BoxCollider2D m_mapBounds;
    private float m_startPosition;
    private float m_length;

    private void Start()
    {
        m_startPosition = transform.position.x;
        m_length = m_mapBounds.bounds.size.x;
    }

    private void LateUpdate()
    {
        float current = (m_cam.transform.position.x * (1 - m_parallaxEffect));
        float target = (m_cam.transform.position.x * m_parallaxEffect);

        transform.position = new Vector3(m_startPosition + target, transform.position.y, transform.position.z);

        if (current > m_startPosition + m_length)
        {
            m_startPosition += m_length;
        }
        else if (current < m_startPosition - m_length)
        {
            m_startPosition -= m_length;
        }
    }
}