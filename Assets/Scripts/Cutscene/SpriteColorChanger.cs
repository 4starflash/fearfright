using System.Collections;
using UnityEngine;

public class SpriteColorChanger : MonoBehaviour
{
    [SerializeField] private float m_fadeDuration = 1.5f;
    [SerializeField] private float m_fadeStart = 1.5f;
    private Material m_spriteMaterial;
    private float m_timer;
    private bool m_faded;

    private void Awake()
    {
        m_spriteMaterial = GetComponent<SpriteRenderer>().material;
        m_faded = false;
    }

    private void Update()
    {
        m_timer += Time.deltaTime;

        if(m_timer >= m_fadeStart && !m_faded)
        {
            StartCoroutine(FadeSprite(0f, 1f, m_fadeDuration));
            m_faded = false;
        }
    }

    private IEnumerator FadeSprite(float startValue, float endValue, float duration)
    {
        float timePassed = 0f;

        while (timePassed < duration)
        {
            timePassed += Time.deltaTime;
            float currentAmount = Mathf.Lerp(startValue, endValue, timePassed / duration);
            m_spriteMaterial.SetFloat("_WhiteAmount", currentAmount);
            yield return null;
        }

        m_spriteMaterial.SetFloat("_WhiteAmount", endValue);
    }
}