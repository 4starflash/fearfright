using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueController : MonoBehaviour
{
    enum DialogueType { School, PreBossFight, Battle, StageClear }
    [SerializeField] private DialogueType m_dialogueType;

    public int dialogueID;

    [Header("Only use if PreBossFight")]
    [SerializeField] private string m_bossFightName;
    private GameObject m_playerGameObject;

    public static Action<PlayerSchoolState> OnEndDialogue;
    public static Action<StageState> OnEndBattleDialogue;

    private void OnEnable()
    {
        StartCoroutine(DialogueSequence());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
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

        else if(m_dialogueType == DialogueType.PreBossFight)
        {
            Locator.Instance.PlayerRespawner.StorePlayerPosBeforeBoss(m_playerGameObject.transform.position); //player will respawn at this point when they return from battle scene
            Locator.Instance.PlayerRespawner.SetCurrentState(RespawnerState.Entering);
            Locator.Instance.SceneChanger.RecordCurrentSceneName();
            Locator.Instance.SceneChanger.LoadSceneByName(m_bossFightName);
        }

        else if (m_dialogueType == DialogueType.Battle)
        {
            OnEndBattleDialogue?.Invoke(StageState.CombatActive);
        }

        else if (m_dialogueType == DialogueType.StageClear)
        {
            Locator.Instance.PlayerRespawner.SetCurrentState(RespawnerState.EndingBattle);
            string sceneToReturnTo = Locator.Instance.SceneChanger.m_sceneData.lastSceneName;
            Locator.Instance.SceneChanger.LoadSceneByName(sceneToReturnTo);
        }
    }

    public void SetPlayerReference(GameObject playerObject)
    {
        m_playerGameObject = playerObject;
    }
}
