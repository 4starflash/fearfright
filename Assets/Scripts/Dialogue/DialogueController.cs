using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueController : MonoBehaviour
{
    public static Action<PlayerSchoolState> OnEndDialogue;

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

    private void EndDialogue()
    {
        gameObject.SetActive(false);
        OnEndDialogue?.Invoke(PlayerSchoolState.Idle);
    }
}
