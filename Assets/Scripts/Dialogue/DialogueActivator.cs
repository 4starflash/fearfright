using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class DialogueActivator : MonoBehaviour
{
    [SerializeField] private GameObject[] m_dialogueBox;

    public void ActivateDialogue(int npcID)
    {
        m_dialogueBox[npcID].SetActive(true);
    }

}