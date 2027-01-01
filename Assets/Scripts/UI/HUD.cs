using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private Image m_healthBar;
    [SerializeField] private Image m_energyBar;
    [SerializeField] private Image m_godEnergyBar;
    [SerializeField] private Image m_bossHealthBar;

    private void OnEnable()
    {
        PlayerBattleController.OnHealthChange += UpdateHealthBar;
        PlayerAbilities.OnEnergyChange += UpdateEnergyBar;
        PlayerGodAbility.OnGodEnergyChange += UpdateGodEnergyBar;
        BossController.OnHealthChange += UpdateBossHealthBar;
    }

    private void OnDisable()
    {
        PlayerBattleController.OnHealthChange -= UpdateHealthBar;
        PlayerAbilities.OnEnergyChange -= UpdateEnergyBar;
        PlayerGodAbility.OnGodEnergyChange -= UpdateGodEnergyBar;
        BossController.OnHealthChange -= UpdateBossHealthBar;
    }

    private void UpdateHealthBar(float healthRatio)
    {
        m_healthBar.fillAmount = healthRatio;
    }

    private void UpdateEnergyBar(float energyRatio)
    {
        m_energyBar.fillAmount = energyRatio;
    }
    private void UpdateGodEnergyBar(float godEnergyRatio)
    {
        m_godEnergyBar.fillAmount = godEnergyRatio;
    }

    private void UpdateBossHealthBar(float bossHealthRatio)
    {
        m_bossHealthBar.fillAmount = bossHealthRatio;
    }
}
