using System.Collections;
using UnityEngine;
using System;

public enum StageState { DialogueActive, CombatActive }
public class StageManager : MonoBehaviour
{
    public StageState m_currentState;

    public static Action<PlayerState> OnEnterDialogue;
    public static Action<PlayerState> OnExitDialogue;

    public static Action<BossState> OnEnterDialogueBoss;
    public static Action<BossState> OnExitDialogueBoss;

    private void Start()
    {
        SetCurrentState(StageState.DialogueActive); 
    }

    private void OnEnable()
    {
        DialogueController.OnEndBattleDialogue += SetCurrentState;
    }

    private void OnDisable()
    {
        DialogueController.OnEndBattleDialogue -= SetCurrentState;
    }

    private void SetCurrentState(StageState state)
    {
        m_currentState = state;
        switch (m_currentState)
        {
            case StageState.DialogueActive:
                DialogueActive();
                break;
            case StageState.CombatActive:
                CombatActive();
                break;
        }
    }

    // Change player and boss states to Talking
    // Player can only shoot when not in talk
    // Phooters on boss are deactivated when entering talk
    private void DialogueActive()
    {
        Locator.Instance.DialogueActivator.ActivateDialogue(0);
        OnEnterDialogue?.Invoke(PlayerState.Talking);
        OnEnterDialogueBoss?.Invoke(BossState.Talking);
    }

    // Change state of player and boss to fight
    // Boss next phase is activated when combat state is entered
    private void CombatActive()
    {
        OnExitDialogue?.Invoke(PlayerState.Idle);
        OnExitDialogueBoss?.Invoke(BossState.Fighting);
    }

}
