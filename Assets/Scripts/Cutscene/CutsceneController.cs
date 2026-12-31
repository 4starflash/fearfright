using System.Collections;
using UnityEngine;

public class CutsceneController : MonoBehaviour
{
    [Header("Use if calling cs from playerCont")]
    [SerializeField] private GameObject m_csObject;
    private GameObject m_currentCs;

    [Header("Scene Change Settings")]
    [SerializeField] private bool m_sceneChanger;
    [SerializeField] private string m_sceneName;

    public void StartCutscene()
    {
        StartCoroutine(SpawnCutscene(m_csObject));
    }

    public void StartCutsceneWithPrefab(GameObject givenCs)
    {
        StartCoroutine(SpawnCutscene(givenCs));
        PlayerLocator.Instance.PlayerSchoolController.SetCurrentState(PlayerSchoolState.InCutscene);
    }

    private IEnumerator SpawnCutscene(GameObject cutscene)
    {
        m_currentCs = Instantiate(cutscene, Vector3.zero, Quaternion.identity);
        Debug.Log("in cutscene");
        yield return null;
    }

    public void EndCutscene()
    {
        m_currentCs.SetActive(false);
        if (m_sceneChanger)
        {
            Locator.Instance.SceneChanger.LoadSceneByName(m_sceneName);
        }
    }
}
