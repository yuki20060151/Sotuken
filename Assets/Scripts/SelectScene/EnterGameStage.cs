using System;
using UnityEngine;

public class EnterGameStage : MonoBehaviour
{
    GameSettingManager gameSettingManager;

    [NonSerialized] public int playerCount;
    int maxPlayerCount;

    public void SetPlayerCount(int count)
    {
        playerCount = 0;
        maxPlayerCount = count;
    }

    private void Awake()
    {
        gameSettingManager = FindAnyObjectByType<GameSettingManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        playerCount++;
        if (playerCount == maxPlayerCount)
        {
            print("‘Sˆõ“ü‚Á‚½");
            FindAnyObjectByType<Loader>().OnLoad("GameScene");
        }
    }
}