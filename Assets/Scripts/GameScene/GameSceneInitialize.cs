using UnityEngine;

public class GameSceneInitialize : MonoBehaviour
{
    GameSettingManager gsm;
    private void Awake()
    {
        gsm = FindAnyObjectByType<GameSettingManager>();
        gsm.AllAllowPlayerControll();
        gsm.PlayerSpawn();
    }
}