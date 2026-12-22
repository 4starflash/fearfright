using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Locator : MonoBehaviour
{
    public static Locator Instance { get; private set; }
    public DialogueActivator DialogueActivator { get; private set; }
    public SceneChanger SceneChanger { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        GameObject DialogueActivatorObject = GameObject.FindWithTag("UI");
        DialogueActivator = DialogueActivatorObject.GetComponent<DialogueActivator>();

        GameObject SceneChangerObject = GameObject.FindWithTag("GameController");
        SceneChanger = SceneChangerObject.GetComponent<SceneChanger>();
    }
}