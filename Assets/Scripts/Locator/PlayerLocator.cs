using UnityEngine;

public class PlayerLocator : MonoBehaviour
{
    public static PlayerLocator Instance { get; private set; }
    public PlayerBattleController PlayerBattleController { get; private set; }
    public GameObject PlayerBattleObject;
    public PlayerSchoolController PlayerSchoolController { get; private set; }
    public GameObject PlayerSchoolObject;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    public void SetPlayerBattleRef(GameObject playerObject)
    {
        PlayerBattleObject = playerObject;
        PlayerBattleController = PlayerBattleObject.GetComponent<PlayerBattleController>();
    }

    public void SetPlayerSchoolRef(GameObject playerObject)
    {
        PlayerSchoolObject = playerObject;
        PlayerSchoolController = PlayerSchoolObject.GetComponent<PlayerSchoolController>();
    }
}
