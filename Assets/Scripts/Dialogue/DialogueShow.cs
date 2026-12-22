using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueShow : DialogueTemplate
{
    private Text m_textHolder;

    [Header("Text Options")]
    [SerializeField] private string m_dialogue;

    [Header("Delay")]
    [SerializeField] private float m_delay;
    [SerializeField] private float m_pause;

    [Header("Character Image")]
    [SerializeField] private Sprite m_characterSprite;
    [SerializeField] private Image m_imageHolder;


    private void Awake()
    {
        m_textHolder = GetComponent<Text>();
        m_textHolder.text = "";

        m_imageHolder.sprite = m_characterSprite;
        m_imageHolder.preserveAspect = true;
    }

    private void OnEnable()
    {
        StartCoroutine(TypeText(m_dialogue, m_textHolder, m_delay, m_pause));
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        m_textHolder = GetComponent<Text>();
        m_textHolder.text = "";
    }

}
