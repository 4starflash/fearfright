using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueController : MonoBehaviour
{
    enum DialogueType { School, Battle, StageClear }
    [SerializeField] private DialogueType m_dialogueType;

    public static Action<PlayerSchoolState> OnEndDialogue;
    public static Action<StageState> OnEndBattleDialogue;

    private void OnEnable()
    {
        StartCoroutine(DialogueSequence());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            EndDialogue();
        }
    }

    private IEnumerator DialogueSequence()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Deactivate();
            transform.GetChild(i).gameObject.SetActive(true);
            yield return new WaitUntil(() => transform.GetChild(i).GetComponent<DialogueShow>().Finished);
            Debug.Log("End line");
        }

        EndDialogue();
        Debug.Log("End talk");

    }

    private void Deactivate()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }
    }

    //invoke to stage manager for battle scenes to change state to combat active
    private void EndDialogue()
    {
        gameObject.SetActive(false);

        if(m_dialogueType == DialogueType.School)
        {
            OnEndDialogue?.Invoke(PlayerSchoolState.Idle);
        }

        else if(m_dialogueType == DialogueType.Battle)
        {
            OnEndBattleDialogue?.Invoke(StageState.CombatActive);
        }

        else if(m_dialogueType == DialogueType.StageClear)
        {
            //return to school scene
            Debug.Log("Stage Clear");
        }
    }
}
