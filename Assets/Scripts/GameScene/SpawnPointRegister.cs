using UnityEngine;

public class SpawnPointRegister : MonoBehaviour
{
    private void Start()
    {
        FindAnyObjectByType<GameSettingManager>().RegistSpawnPoint(transform);
    }
}