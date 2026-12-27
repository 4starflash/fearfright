using UnityEngine;
using System;

public enum DoorState { Open, Closed }
public class DoorController : MonoBehaviour
{
    [SerializeField] private DoorState m_currentState;
    [SerializeField] private string m_doorSceneName;

    public static Action<string> OnContact;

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
