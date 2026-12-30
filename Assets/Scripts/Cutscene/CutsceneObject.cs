using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CutsceneObject : MonoBehaviour
{
    private enum CutsceneState { FadingIn, Moving, Idle }
    private CutsceneState m_currentState;

    [Header("Fade In Settings")]
    [SerializeField] private float m_StartFadeIn = 0f;
    [SerializeField] private float m_EndFadeIn = 0.2f;
    private SpriteRenderer m_spriteRenderer;
    private Color color;

    [Header("Movement Settings")]
    [SerializeField] private Transform m_targetLocation;
    [SerializeField] private float m_delayBeforeStart;
    [SerializeField] private float m_movementDuration;
    private float m_timer = 0f;

    [Header("Duration Settings")]
    [SerializeField] private float m_timeUntilVanish = 0f;

    private void Start()
    {
        m_spriteRenderer = GetComponent<SpriteRenderer>();
        m_currentState = CutsceneState.FadingIn;

        color = m_spriteRenderer.color;
        color.a = 0f;
        m_spriteRenderer.color = color;
    }

    private void Update()
    {
        m_timer += Time.deltaTime;

        if (m_currentState == CutsceneState.FadingIn && m_timer >= m_StartFadeIn)
        {
            StartCoroutine(FadeIn());
            SetCurrentState(CutsceneState.Moving);
        }

        if (m_currentState == CutsceneState.Moving && m_targetLocation != null && m_timer >= m_delayBeforeStart)
        {
            StartCoroutine(MoveToTarget(m_targetLocation.position, m_movementDuration));
            SetCurrentState(CutsceneState.Idle);
        }

        if(m_timeUntilVanish != 0 && m_timer >= m_timeUntilVanish)
        {
            gameObject.SetActive(false);
        }
    }

    private void SetCurrentState(CutsceneState state)
    {
        m_currentState = state;
    }

    private IEnumerator FadeIn()
    {
        float elapsedTime = 0f;

        while (m_timer >= m_StartFadeIn && m_timer <= m_EndFadeIn)
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Clamp(elapsedTime / (m_EndFadeIn - m_StartFadeIn), 0f, 1f);
            m_spriteRenderer.color = color;
            yield return null;
        }

        color.a = 1f;
        m_spriteRenderer.color = color;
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
