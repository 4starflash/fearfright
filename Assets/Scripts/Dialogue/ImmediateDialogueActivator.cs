using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImmediateDialogueActivator : MonoBehaviour
{
    [SerializeField] private int m_dialogueID;
    private void Start()
    {
        Locator.Instance.DialogueActivator.ActivateDialogue(m_dialogueID);
    }
}
