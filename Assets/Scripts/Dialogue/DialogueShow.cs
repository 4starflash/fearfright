using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueShow : DialogueTemplate
{
    private Text m_textHolder;

    [Header("Text Options")]
    [SerializeField] private string m_speakerName;
    [SerializeField] private Text m_nameTag;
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
    [SerializeField] private bool m_leftSideSpeaker;


    private void Awake()
    {
        m_textHolder = GetComponent<Text>();
        m_textHolder.text = "";

        m_imageHolderLeft.sprite = m_characterSpriteLeft;
        m_imageHolderLeft.preserveAspect = true;
        m_imageHolderRight.sprite = m_characterSpriteRight;
        m_imageHolderRight.preserveAspect = true;

        if(m_leftSideSpeaker == true)
        {
            m_imageHolderRight.color = new Color(m_brightness, m_brightness, m_brightness, m_imageHolderRight.color.a);
        }
        else
        {
            m_imageHolderLeft.color = new Color(m_brightness, m_brightness, m_brightness, m_imageHolderLeft.color.a);
        }
    }

    private void OnEnable()
    {
        m_nameTag.text = m_speakerName;
        StartCoroutine(TypeText(m_dialogue, m_textHolder, m_delay, m_pause));
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        m_textHolder = GetComponent<Text>();
        m_textHolder.text = "";
    }

}
