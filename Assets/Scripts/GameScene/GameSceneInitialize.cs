using UnityEngine;

public class GameSceneInitialize : MonoBehaviour
{
    [SerializeField] Transform[] spawnPoints;

    GameSettingManager gsm;
    private void Awake()
    {
        gsm = FindAnyObjectByType<GameSettingManager>();
        gsm.ResetSpawnPoint();
        gsm.RegistSpawnPoint(spawnPoints);
        gsm.UpdatePlayersCamera();
        gsm.AllAllowPlayerControll();
        gsm.PlayerSpawn();
    }
}