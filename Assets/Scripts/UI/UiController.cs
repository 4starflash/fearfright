using UnityEngine;
using UnityEngine.UI;

public class UiController : MonoBehaviour
{
    [SerializeField] private GameObject m_menuUI;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }
    }

    private void ToggleMenu()
    {
        if(GameManager.Instance.m_gameStateData.currentStatus == GameStatus.Paused)
        {
            m_menuUI.SetActive(false);
            GameManager.Instance.SetCurrentStatus(GameStatus.Playing);
        }

        else
        {
            m_menuUI.SetActive(true);
            GameManager.Instance.SetCurrentStatus(GameStatus.Paused);
        }
    }
}
