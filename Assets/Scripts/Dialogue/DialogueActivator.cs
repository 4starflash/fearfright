using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueActivator : MonoBehaviour
{
    [SerializeField] private DialogueController[] m_dialogue;
    [SerializeField] private GameObject m_leftSideNameTag;
    [SerializeField] private GameObject m_rightSideNameTag;
    [SerializeField] private GameObject m_leftSideIcon;
    [SerializeField] private GameObject m_rightSideIcon;

    public void ActivateDialogue(int npcID)
    {
        m_leftSideNameTag.SetActive(true);
        m_rightSideNameTag.SetActive(true);
        m_leftSideIcon.SetActive(true);
        m_rightSideIcon.SetActive(true);

        foreach (DialogueController dialogue in m_dialogue)
        {
            if (dialogue.dialogueID == npcID)
            {
                dialogue.gameObject.SetActive(true);
                break;
            }
        }
    }

    public void DeactivateDialogue()
    {
        m_leftSideNameTag.SetActive(false);
        m_rightSideNameTag.SetActive(false);
        m_leftSideIcon.SetActive(false);
        m_rightSideIcon.SetActive(false);
    }

}