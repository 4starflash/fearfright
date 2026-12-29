using UnityEngine;

public class NpcManager : MonoBehaviour
{
    [Header("Npc Prefabs")]
    [SerializeField] private GameObject[] m_noBossNpc;
    [SerializeField] private GameObject[] m_postBookNpc;
    [SerializeField] private GameObject[] m_postWatchedNpc;
    [SerializeField] private GameObject[] m_postNeedleNpc;
    [SerializeField] private GameObject[] m_postSpiralNpc;
    [SerializeField] private GameObject[] m_postSpiderNpc;

    [Header("Spawn Locations")]
    [SerializeField] private Transform[] m_noBossSpawn;
    [SerializeField] private Transform[] m_postBookSpawn;
    [SerializeField] private Transform[] m_postWatchedSpawn;
    [SerializeField] private Transform[] m_postNeedleSpawn;
    [SerializeField] private Transform[] m_postSpiralSpawn;
    [SerializeField] private Transform[] m_postSpiderSpawn;

    private void Start()
    {
        SpawnNpc();
    }

    private void SpawnNpc()
    {
        switch (GameManager.Instance.m_gameStateData.currentState)
        {
            case GameState.NoBossesDefeated:
                NoBossSpawn();
                break;
            case GameState.BookDefeated:
                PostBookSpawn();
                break;
            case GameState.WatchedDefeated:
                //something
                break;
            case GameState.NeedleDefeated:
                //something
                break;
            case GameState.SpiralDefeated:
                //something
                break;
            case GameState.SpiderDefeated:
                //something
                break;
        }
    }

    private void NoBossSpawn()
    {
        if(m_noBossNpc.Length != 0)
        {
            for (int i = 0; i < m_noBossNpc.Length; i++)
            {
                Instantiate(m_noBossNpc[i], m_noBossSpawn[i].position, Quaternion.identity);
            }
        }
    }

    private void PostBookSpawn()
    {
        if (m_postBookNpc.Length != 0)
        {
            for (int i = 0; i < m_postBookNpc.Length; i++)
            {
                Instantiate(m_postBookNpc[i], m_postBookSpawn[i].position, Quaternion.identity);
            }   
        }
    }
}
