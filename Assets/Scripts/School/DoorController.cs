using System;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public enum DoorState { Opened, Closed }
public class DoorController : MonoBehaviour
{
    [SerializeField] private DoorState m_currentState;
    [SerializeField] private string m_doorSceneName;
    private BoxCollider2D m_boxCollider;

    [SerializeField] private GameState[] m_whenToOpen;

    public static Action<string> OnContact;

    private void Awake()
    {
        m_boxCollider = GetComponent<BoxCollider2D>();
    }
    private void Start()
    {
        bool opened = System.Array.Exists(m_whenToOpen, element => element == GameManager.Instance.m_gameStateData.currentState);
        if (opened)
        {
            SetCurrentState(DoorState.Opened);
        }
        else
        {
            SetCurrentState(DoorState.Closed);
        }
    }

    public void SetCurrentState(DoorState state)
    {
        m_currentState = state;

        switch (m_currentState)
        {
            case DoorState.Opened:
                m_boxCollider.enabled = true;
                break;
            case DoorState.Closed:
                m_boxCollider.enabled = false;
                break;
        }
    }
    private void OnContactWithDoor()
    {
        OnContact?.Invoke(m_doorSceneName);
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player"))
        {
            OnContactWithDoor();
        }
    }
}
