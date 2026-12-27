using System.Collections;
using UnityEngine;
using System;

public enum StageState { DialogueActive, CombatActive }
public class StageManager : MonoBehaviour
{
    public StageState m_currentState;
    private int m_currentDialogue;
    private bool m_currentlySpeaking;

    public static Action<PlayerState> OnEnterDialogue;
    public static Action<PlayerState> OnExitDialogue;

    public static Action<BossState> OnEnterDialogueBoss;
    public static Action<BossState> OnExitDialogueBoss;

    private void Awake()
    {
        m_currentDialogue = 0;
        m_currentlySpeaking = false;
    }
    private void Start()
    {
        SetCurrentState(StageState.DialogueActive);
    }

    private void OnEnable()
    {
        DialogueController.OnEndBattleDialogue += SetCurrentState;
        BossController.OnDialoguePartTwo += SetCurrentState;
        BossController.OnBossDead += SetCurrentState;
        
    }

    private void OnDisable()
    {
        DialogueController.OnEndBattleDialogue -= SetCurrentState;
        BossController.OnDialoguePartTwo -= SetCurrentState;
        BossController.OnBossDead -= SetCurrentState;
    }

    private void SetCurrentState(StageState state)
    {
        m_currentState = state;
        switch (m_currentState)
        {
            case StageState.DialogueActive:
                if(!m_currentlySpeaking)
                {
                    DialogueActive();
                }
                break;
            case StageState.CombatActive:
                CombatActive();
                break;
        }
    }

    // Change player and boss states to Talking
    // Player can only shoot when not in talk
    // Shooters on boss are deactivated when entering talk
    private void DialogueActive()
    {
        Locator.Instance.DialogueActivator.ActivateDialogue(m_currentDialogue);
        OnEnterDialogue?.Invoke(PlayerState.Talking);
        OnEnterDialogueBoss?.Invoke(BossState.Talking);

        // Next time this method is called, the next set of dialogue will play
        m_currentDialogue += 1;
        // prevents method from being called twice if two bullets hit boss as dialogue is activated
        m_currentlySpeaking = true;
    }

    // Change state of player and boss to fight
    // Boss next phase is activated when combat state is entered
    private void CombatActive()
    {
        OnExitDialogue?.Invoke(PlayerState.Combat);
        OnExitDialogueBoss?.Invoke(BossState.Fighting);
        m_currentlySpeaking = false;
    }

}
