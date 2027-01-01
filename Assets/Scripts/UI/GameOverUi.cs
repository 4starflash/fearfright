using UnityEngine;
using UnityEngine.UI;

public class GameOverUi : MonoBehaviour
{
    [SerializeField] private GameObject m_menuUI;
    private void Start()
    {
        HideGameOverScreen();
    }

    private void OnEnable()
    {
        PlayerBattleController.OnDeath += ShowGameOverScreen;
    }
    private void OnDisable()
    {
        PlayerBattleController.OnDeath -= ShowGameOverScreen;
    }

    private void ShowGameOverScreen()
    {
        m_menuUI.SetActive(true);
        GameManager.Instance.SetCurrentStatus(GameStatus.Paused);
    }

    private void HideGameOverScreen()
    {
        m_menuUI.SetActive(false);
        GameManager.Instance.SetCurrentStatus(GameStatus.Playing);
    }
}
