using UnityEngine;
using UnityEngine.UI;

public class LoadingScreenSelector : MonoBehaviour
{
    [SerializeField] private Sprite[] m_loadingScreenImages;
    [SerializeField] private Image m_loadingScreen;

    private void Start()
    {
        int randomImage = Random.Range(0, m_loadingScreenImages.Length);
        m_loadingScreen.sprite = m_loadingScreenImages[randomImage];
    }
}
