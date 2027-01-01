using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenCurtains : MonoBehaviour
{
    [SerializeField] private GameObject m_curtainObject;
    [SerializeField] private Image[] m_curtains;
    [SerializeField] private float m_duration;

    private void Awake()
    {
        m_curtainObject.SetActive(true);
    }

    private void Start()
    {
        StartCoroutine(DrainOverTime(m_duration, m_curtains[0]));
        StartCoroutine(DrainOverTime(m_duration, m_curtains[1]));

    }

    private IEnumerator DrainOverTime(float duration, Image curtain)
    {
        float timePassed = 0f;

        curtain.fillAmount = 1f;

        while (timePassed < duration)
        {
            timePassed += Time.deltaTime;
            curtain.fillAmount = Mathf.Lerp(1f, 0f, timePassed / duration);
            yield return null;
        }

        curtain.fillAmount = 0f;
        m_curtainObject.SetActive(false);
    }
}