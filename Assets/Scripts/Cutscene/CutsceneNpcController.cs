using UnityEngine;
using System.Collections;

public class CutsceneNpcController : MonoBehaviour
{
    private bool m_nearPlayer;
    [SerializeField] private GameObject m_npcToSpawnAfter;
    [SerializeField] private Vector3 m_npcSpawnPosition;

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        if (m_nearPlayer)
        {
            if (Input.GetKeyDown(KeyCode.Z))
            {
                StartCoroutine(DestroyObject());
            }
        }
    }
    private IEnumerator DestroyObject()
    {
        if (m_npcToSpawnAfter != null)
        {
            Instantiate(m_npcToSpawnAfter, m_npcSpawnPosition, Quaternion.identity);
        }

        yield return null;
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            m_nearPlayer = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            m_nearPlayer = false;
        }
    }
}
