using System;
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

    public static Action<float> OnEnergyChange;

    private void Start()
    {
        m_abilityOptions.SetActive(false);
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
    }

    //Hide ability UI
    private void HideAbilityOptions()
    {
        m_abilityOptions.SetActive(false);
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

    private void UpdateEnergy(float value)
    {
        if (m_playerData.currentEnergy + value > m_playerData.maxEnergy)
        {
            m_playerData.currentEnergy = m_playerData.maxEnergy;
        }
        else
        {
            m_playerData.currentEnergy += value;
        }

        float currentRatio = m_playerData.currentEnergy / m_playerData.maxEnergy;
        OnEnergyChange?.Invoke(currentRatio);
    }

    public void AbilityFlammable()
    {
        Debug.Log("Fire attack!");
        UpdateEnergy(-10);
    }

    public void AbilityExplosive()
    {
        Debug.Log("Bomb attack!");
        UpdateEnergy(-50);
    }

    public void AbilityHighVoltage()
    {
        Debug.Log("Lightning attack!");
        UpdateEnergy(-15);
    }

    public void AbilityLowTemperature()
    {
        Debug.Log("Ice attack!");
        UpdateEnergy(-25);
    }
}
