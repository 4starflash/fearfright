using System;
using System.Collections;
using UnityEngine;

public class DialogueController : MonoBehaviour
{
    enum DialogueType { School, SwitchSchoolScene, PreBossFight, Battle, StageClear, PreCutscene }
    [SerializeField] private DialogueType m_dialogueType;

    public int dialogueID;

    [Header("Only use if SwitchSchoolScene or PreBossFight")]
    [SerializeField] private string m_newSceneName;
    private GameObject m_playerGameObject;

    [Header("Only use if PreCutscene")]
    [SerializeField] private GameObject m_cutscenePrefab;

    public static Action<PlayerSchoolState> OnEndDialogue;
    public static Action<StageState> OnEndBattleDialogue;

    private void OnEnable()
    {
        StartCoroutine(DialogueSequence());
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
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
        Locator.Instance.DialogueActivator.DeactivateDialogue();

        switch (m_dialogueType)
        {
            case DialogueType.School:
                OnEndDialogue?.Invoke(PlayerSchoolState.Idle);
                break;

            case DialogueType.SwitchSchoolScene:
                Locator.Instance.PlayerRespawner.SetCurrentState(RespawnerState.Entering);
                Locator.Instance.SceneChanger.LoadSceneByName(m_newSceneName);
                break;

            case DialogueType.PreBossFight:
                Locator.Instance.PlayerRespawner.StorePlayerPosBeforeBoss(m_playerGameObject.transform.position); //player will respawn at this point when they return from battle scene
                Locator.Instance.PlayerRespawner.SetCurrentState(RespawnerState.Entering);
                Locator.Instance.SceneChanger.RecordCurrentSceneName();
                Locator.Instance.SceneChanger.LoadSceneByName(m_newSceneName);
                break;

            case DialogueType.Battle:
                OnEndBattleDialogue?.Invoke(StageState.CombatActive);
                break;

            case DialogueType.StageClear:
                Locator.Instance.PlayerRespawner.SetCurrentState(RespawnerState.EndingBattle);
                string sceneToReturnTo = Locator.Instance.SceneChanger.m_sceneData.lastSceneName;
                Locator.Instance.SceneChanger.LoadSceneByName(sceneToReturnTo);
                break;

            case DialogueType.PreCutscene:
                Locator.Instance.CutsceneController.StartCutsceneWithPrefab(m_cutscenePrefab);
                break;
        }
    }

    public void SetPlayerReference(GameObject playerObject)
    {
        m_playerGameObject = playerObject;
    }
}
