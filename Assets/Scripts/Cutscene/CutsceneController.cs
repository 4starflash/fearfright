using System.Collections;
using UnityEngine;

public class CutsceneController : MonoBehaviour
{
    [SerializeField] private GameObject m_csObject;

    private void Update()
    {
        if (Input.GetKey(KeyCode.C))
        {
            StartCutscene();
        }
    }
    private void StartCutscene()
    {
        m_csObject.SetActive(true);
    }
}
