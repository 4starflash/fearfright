using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueShow : DialogueTemplate
{
    private Text m_textHolder;
    private enum SpeakerSide { Left, Right };
    [SerializeField] private SpeakerSide m_speakerSide;

    [Header("Text Options")]
    [SerializeField] private string m_speakerName;
    [SerializeField] private Text m_nameTagLeft;
    [SerializeField] private Text m_nameTagRight;
    [SerializeField] private GameObject m_nameTagBoxLeft;
    [SerializeField] private GameObject m_nameTagBoxRight;
    [SerializeField] private string m_dialogue;

    [Header("Delay")]
    [SerializeField] private float m_delay;
    [SerializeField] private float m_pause;

    [Header("Character Image")]
    [SerializeField] private Sprite m_characterSpriteLeft;
    [SerializeField] private Sprite m_characterSpriteRight;
    [SerializeField] private Image m_imageHolderLeft;
    [SerializeField] private Image m_imageHolderRight;

    [SerializeField] private float m_brightness = 0.5f;

    [Header("Camera Setting")]
    [SerializeField] private bool m_shakeCamera;
    [SerializeField] private float m_shakeMagnitude = 1f;
    [SerializeField] private float m_shakeDuration = 0.5f;


    private void Awake()
    {
        m_textHolder = GetComponent<Text>();
        m_textHolder.text = "";
    }

    private void OnEnable()
    {
        m_imageHolderLeft.sprite = m_characterSpriteLeft;
        m_imageHolderLeft.preserveAspect = true;
        m_imageHolderRight.sprite = m_characterSpriteRight;
        m_imageHolderRight.preserveAspect = true;

        switch (m_speakerSide)
        {
            case SpeakerSide.Left:
                m_nameTagLeft.text = m_speakerName;
                m_nameTagRight.text = "";
                m_nameTagBoxRight.SetActive(false);
                m_nameTagBoxLeft.SetActive(true);
                m_imageHolderLeft.color = new Color(1f, 1f, 1f, m_imageHolderRight.color.a);
                m_imageHolderRight.color = new Color(m_brightness, m_brightness, m_brightness, m_imageHolderRight.color.a);
                break;
            case SpeakerSide.Right:
                m_nameTagLeft.text = "";
                m_nameTagRight.text = m_speakerName;
                m_nameTagBoxRight.SetActive(true);
                m_nameTagBoxLeft.SetActive(false);
                m_imageHolderLeft.color = new Color(m_brightness, m_brightness, m_brightness, m_imageHolderLeft.color.a);
                m_imageHolderRight.color = new Color(1f, 1f, 1f, m_imageHolderRight.color.a);
                break;
        }

        if (m_shakeCamera)
        {
            CameraShaker.Instance.StartShake(m_shakeDuration, m_shakeMagnitude);
        }

        StartCoroutine(TypeText(m_dialogue, m_textHolder, m_delay, m_pause));
    }


    protected override void OnDisable()
    {
        base.OnDisable();
        m_textHolder = GetComponent<Text>();
        m_textHolder.text = "";
    }

}
