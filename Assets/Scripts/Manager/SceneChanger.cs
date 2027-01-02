using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneChanger : MonoBehaviour
{
    public SceneData m_sceneData;
    [SerializeField] private GameObject m_loadingScreen;
    [SerializeField] private Image m_progressBar;
    [SerializeField] private GameObject m_promptText;

    [Header("Use if Main Menu")]
    [SerializeField] private RespawnerData m_respawnerData;

    public void LoadSceneByName(string sceneName)
    {
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    public void LoadCurrentScene()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        StartCoroutine(LoadSceneRoutine(currentSceneName));
    }

    public void LoadFromMainMenu()
    {
        GameManager.Instance.SetCurrentState(GameState.NoBossesDefeated); // resets game back to beginning
        m_respawnerData.currentState = RespawnerState.Entering;
        StartCoroutine(LoadSceneRoutine("Room201"));
    }

    // stores the last visited scene before entering battle scene
    public void RecordCurrentSceneName()
    {
        m_sceneData.lastSceneName = SceneManager.GetActiveScene().name;
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        m_loadingScreen.SetActive(true);
        m_promptText.SetActive(false);

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            m_progressBar.fillAmount = progress;

            if (operation.progress >= 0.9f)
            {
                // Show the "Press any key to continue" text
                m_promptText.SetActive(true);

                // Wait for any key or mouse click before switching to next scene
                if (Input.anyKeyDown)
                {
                    operation.allowSceneActivation = true;
                }
            }

            yield return null;
        }
    }

}
