using UnityEngine;

public class SpawnPointRegister : MonoBehaviour
{
    private void Awake()
    {
        FindAnyObjectByType<GameSettingManager>().RegistSpawnPoint(transform);
    }
}