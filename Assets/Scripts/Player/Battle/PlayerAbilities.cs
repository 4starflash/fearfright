using System;
using UnityEngine;

public enum AbilitySelection { None, Up, Right, Down, Left }
public class PlayerAbilities : MonoBehaviour
{
    [Header("Ability Components")]
    [SerializeField] private AbilitySelection currentAbility;
    [SerializeField] private PlayerBattleData m_playerData;
    [SerializeField] private GameObject[] m_abilityOptions = new GameObject[4];
    [SerializeField] private SpriteRenderer[] m_abilitySprite = new SpriteRenderer[4];
    [SerializeField] private GameObject m_magicRing;

    [Header("Ability Prefabs - test purposes")]
    [SerializeField] private GameObject m_abilityPrefab;

    public static Action<float> OnEnergyChange;

    private void Start()
    {
        currentAbility = AbilitySelection.None;

        for (int i = 0; i < m_abilityOptions.Length; i++)
        {
            m_abilityOptions[i].SetActive(false);
            m_abilitySprite[i] = m_abilityOptions[i].GetComponent<SpriteRenderer>();

            if (m_abilitySprite[i] != null)
            {
                Color c = m_abilitySprite[i].color;
                m_abilitySprite[i].color = new Color(c.r, c.g, c.b, 0.2f);
            }
        }
        m_magicRing.SetActive(false);
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        if (m_playerData.currentState == PlayerState.Combat)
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

        if(m_playerData.currentState == PlayerState.Talking)
        {
            HideAbilityOptions();
        }
    }

    // Show ability UI
    private void ShowAbilityOptions()
    {
        m_magicRing.SetActive(true);
        for (int i = 0; i < m_abilityOptions.Length; i++)
            m_abilityOptions[i].SetActive(true);
    }

    // Hide ability UI
    private void HideAbilityOptions()
    {
        m_magicRing.SetActive(false);
        for (int i = 0; i < m_abilityOptions.Length; i++)
            m_abilityOptions[i].SetActive(false);
    }

    // Light up selected ability UI
    private void BrightenSelectedAbility(int ability)
    {
        for (int i = 0; i < m_abilityOptions.Length; i++)
        {
            Color c = m_abilitySprite[i].color;
            if (i == ability)
            {  
                m_abilitySprite[i].color = new Color(c.r, c.g, c.b, 1f);
            }

            else
            {
                m_abilitySprite[i].color = new Color(c.r, c.g, c.b, 0.2f);
            }
        }
    }

    // Select ability using arrow key input while X is held down
    private void SelectAbility()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            currentAbility = AbilitySelection.Up;
            BrightenSelectedAbility(0);
        }

        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            currentAbility = AbilitySelection.Right;
            BrightenSelectedAbility(1);
        }

        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            currentAbility = AbilitySelection.Down;
            BrightenSelectedAbility(2);
        }

        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            currentAbility = AbilitySelection.Left;
            BrightenSelectedAbility(3);
        }
    }

    //Cast selected ability when X is released
    private void CastAbility()
    {
        switch (currentAbility)
        {
            case AbilitySelection.Up:
                //AbilityFlammable();
                break;
            case AbilitySelection.Right:
                AbilityExplosive();
                break;
            case AbilitySelection.Down:
                //AbilityLowTemperature();
                break;
            case AbilitySelection.Left:
                //AbilityHighVoltage();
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
        if(m_playerData.currentEnergy >= 10)
        {
            UpdateEnergy(-10);
        }
    }

    public void AbilityExplosive()
    {
        Debug.Log("Bomb attack!");
        if (m_playerData.currentEnergy >= 50)
        {
            UpdateEnergy(-50);
            Instantiate(m_abilityPrefab, transform.position, Quaternion.identity);
        }
    }

    public void AbilityHighVoltage()
    {
        Debug.Log("Lightning attack!");
        if (m_playerData.currentEnergy >= 20)
        {
            UpdateEnergy(-10);
        }
    }

    public void AbilityLowTemperature()
    {
        Debug.Log("Ice attack!");
        if (m_playerData.currentEnergy >= 25)
        {
            UpdateEnergy(-25);
        }
    }
}
