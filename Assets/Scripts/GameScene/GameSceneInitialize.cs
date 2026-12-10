using UnityEngine;

public class GameSceneInitialize : MonoBehaviour
{
    GameSettingManager gsm;
    private void Awake()
    {
        gsm = FindAnyObjectByType<GameSettingManager>();
        gsm.ResetSpawnPoint();
        gsm.UpdatePlayersCamera();
        gsm.AllAllowPlayerControll();
        gsm.PlayerSpawn();
    }
}