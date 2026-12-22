using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class DialogueActivator : MonoBehaviour
{
    [SerializeField] private GameObject m_dialogueBox;

    public void ActivateDialogue()
    {
        m_dialogueBox.SetActive(true);
    }

}