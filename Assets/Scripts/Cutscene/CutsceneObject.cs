using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CutsceneObject : MonoBehaviour
{
    [Header("Fade In Settings")]
    [SerializeField] private float m_StartFadeIn = 0f;
    [SerializeField] private float m_EndFadeIn = 0.2f;
    private SpriteRenderer m_spriteRenderer;

    [Header("Movement Settings")]
    [SerializeField] private Transform m_targetLocation;
    [SerializeField] private float m_delayBeforeStart;
    [SerializeField] private float m_movementDuration;
    private float m_timer = 0f;
    private bool m_canMove = true;

    [Header("Duration Settings")]
    [SerializeField] private float m_timeUntilVanish = 0f;

    private void OnEnable()
    {
        m_spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(FadeIn());
        m_canMove = true;
    }

    private void Update()
    {
        m_timer += Time.deltaTime;
        if (m_targetLocation != null && m_timer >= m_delayBeforeStart && m_canMove)
        {
            StartCoroutine(MoveToTarget(m_targetLocation.position, m_movementDuration));
            m_canMove = false;
        }

        if(m_timeUntilVanish != 0 && m_timer >= m_timeUntilVanish)
        {
            gameObject.SetActive(false);
        }
    }

    private IEnumerator FadeIn()
    {
        float elapsedTime = 0f;
        Color color = m_spriteRenderer.color;
        color.a = 0f;
        m_spriteRenderer.color = color;

        while (elapsedTime >= m_StartFadeIn && elapsedTime <= m_EndFadeIn)
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Clamp(elapsedTime / (m_EndFadeIn - m_StartFadeIn), 0f, 1f);
            m_spriteRenderer.color = color;
            yield return null;
        }
    }

    IEnumerator MoveToTarget(Vector3 targetPosition, float timeToMove)
    {
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < timeToMove)
        {
            float time = elapsedTime / timeToMove;

            transform.position = Vector3.Lerp(startPosition, targetPosition, time);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition;
    }
}
