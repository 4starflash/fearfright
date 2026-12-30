using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueActivator : MonoBehaviour
{
    [SerializeField] private DialogueController[] m_dialogue;

    public void ActivateDialogue(int npcID)
    {
        foreach (DialogueController dialogue in m_dialogue)
        {
            if (dialogue.dialogueID == npcID)
            {
                dialogue.gameObject.SetActive(true);
                break;
            }
        }
    }

}