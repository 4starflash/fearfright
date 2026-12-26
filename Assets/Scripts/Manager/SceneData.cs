using UnityEngine;

[CreateAssetMenu(fileName = "SceneData", menuName = "Scriptable Objects/SceneData")]
public class SceneData : ScriptableObject
{

    [ReadOnly][SerializeField] private string m_lastSceneName;
    public string lastSceneName { get => m_lastSceneName; set => m_lastSceneName = value; }
}