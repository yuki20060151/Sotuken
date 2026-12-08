using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnterGameStage : MonoBehaviour
{
    [SerializeField] Transform spawnPoint;
    [NonSerialized] public int playerCount;
    int maxPlayerCount;

    public void SetPlayerCount(int count)
    {
        playerCount = 0;
        maxPlayerCount = count;
    }

    private void OnTriggerEnter(Collider other)
    {
        playerCount++;
        other.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        other.GetComponent<PlayerInput>().DeactivateInput();
        other.transform.position = spawnPoint.position;
        if (playerCount == maxPlayerCount)
        {
            print("‘Sˆõ“ü‚Á‚½");
            FindAnyObjectByType<GameSettingManager>().SelectStage();
        }
    }
}