using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueTemplate : MonoBehaviour
{
    public bool Finished { get; private set; }

    protected IEnumerator TypeText(string input, Text textHolder, float delay, float pause)
    {
        for (int i = 0; i < input.Length; i++)
        {

            textHolder.text += input[i];
            yield return new WaitForSeconds(delay);
        }

        yield return new WaitUntil(() => (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.JoystickButton1)));
        Finished = true;

    }

}

