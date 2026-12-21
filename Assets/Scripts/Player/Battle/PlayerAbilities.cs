using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum AbilitySelection { Up, Right, Down, Left }
public class PlayerAbilities : MonoBehaviour
{
    [SerializeField] private AbilitySelection currentAbility;
    [SerializeField] private PlayerBattleData m_playerData;
    [SerializeField] private GameObject m_abilityOptions;

    private bool m_canCast;

    private void Start()
    {
        m_abilityOptions.SetActive(false);
        m_canCast = true;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            ShowAbilityOptions();
        }

        if (Input.GetKeyUp(KeyCode.X))
        {
            CastAbility();
        }

        if (Input.GetKey(KeyCode.X))
        {
            SelectAbility();
        }
    }

    //Show ability UI
    private void ShowAbilityOptions()
    {
        m_abilityOptions.SetActive(true);
        m_canCast = true;
    }

    //Hide ability UI
    private void HideAbilityOptions()
    {
        m_abilityOptions.SetActive(false);
        m_canCast = false;
    }

    //Select ability using arrow key input while X is held down
    private void SelectAbility()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            currentAbility = AbilitySelection.Up;
        }

        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            currentAbility = AbilitySelection.Right;
        }

        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            currentAbility = AbilitySelection.Down;
        }

        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            currentAbility = AbilitySelection.Left;
        }
    }

    //Cast selected ability when X is released
    private void CastAbility()
    {
        switch (currentAbility)
        {
            case AbilitySelection.Up:
                AbilityFlammable();
                break;
            case AbilitySelection.Right:
                AbilityExplosive();
                break;
            case AbilitySelection.Down:
                AbilityLowTemperature();
                break;
            case AbilitySelection.Left:
                AbilityHighVoltage();
                break;
        }

        HideAbilityOptions();
    }

    public void AbilityFlammable()
    {
        Debug.Log("Fire attack!");
    }

    public void AbilityExplosive()
    {
        Debug.Log("Bomb attack!");
    }

    public void AbilityHighVoltage()
    {
        Debug.Log("Lightning attack!");
    }

    public void AbilityLowTemperature()
    {
        Debug.Log("Ice attack!");
    }
}
