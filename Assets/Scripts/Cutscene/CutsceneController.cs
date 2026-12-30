using System.Collections;
using UnityEngine;

public class CutsceneController : MonoBehaviour
{
    [SerializeField] private GameObject m_csObject;
    private GameObject m_currentCs;

    public void StartCutscene()
    {
        StartCoroutine(SpawnCutscene());
    }

    private IEnumerator SpawnCutscene()
    {
        m_currentCs = Instantiate(m_csObject, Vector3.zero, Quaternion.identity);
        Debug.Log("in cutscene");
        yield return null;
    }

    public void EndCutscene()
    {
        m_currentCs.SetActive(false);
    }
}
