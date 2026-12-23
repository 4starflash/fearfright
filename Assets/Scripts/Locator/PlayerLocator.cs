using UnityEngine;

public class PlayerLocator : MonoBehaviour
{
    public static PlayerLocator Instance { get; private set; }
    public PlayerBattleController PlayerBattleController { get; private set; }
    public GameObject PlayerBattleObject;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        PlayerBattleObject = GameObject.FindWithTag("Player");
        PlayerBattleController = PlayerBattleObject.GetComponent<PlayerBattleController>();
    }
}
