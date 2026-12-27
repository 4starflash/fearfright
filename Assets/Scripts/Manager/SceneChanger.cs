using UnityEngine.SceneManagement;
using UnityEngine;

public class SceneChanger : MonoBehaviour
{
    public SceneData m_sceneData;

    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    // stores the last visited scene before entering battle scene
    public void RecordCurrentSceneName()
    {
        m_sceneData.lastSceneName = SceneManager.GetActiveScene().name;
    }
    
}
