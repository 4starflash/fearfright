using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private Image HealthBar;
    [SerializeField] private Image EnergyBar;

    private void OnEnable()
    {
        PlayerBattleController.OnHealthChange += UpdateHealthBar;
        PlayerAbilities.OnEnergyChange += UpdateEnergyBar;
    }

    private void OnDisable()
    {
        PlayerBattleController.OnHealthChange -= UpdateHealthBar;
        PlayerAbilities.OnEnergyChange -= UpdateEnergyBar;
    }

    private void UpdateHealthBar(float healthRatio)
    {
        HealthBar.fillAmount = healthRatio;
    }

    private void UpdateEnergyBar(float energyRatio)
    {
        EnergyBar.fillAmount = energyRatio;
    }
}
