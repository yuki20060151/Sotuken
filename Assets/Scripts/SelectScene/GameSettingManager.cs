using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameSettingManager : MonoBehaviour
{
    [SerializeField] string[] scenesName;

    int gameRound;
    List<Transform> spawnPoints = new List<Transform>();
    Dictionary<PlayerInput, TopDownRigid> playerInfos = new Dictionary<PlayerInput, TopDownRigid>();

    void Awake()
    {
        DontDestroyOnLoad(this);
        gameRound = 0;
    }

    public void AddPlayerInfo(PlayerInput[] infos)
    {
        for (int i = 0; i < infos.Length; i++)
        {
            if (infos[i] == null) continue;
            playerInfos.Add(infos[i], infos[i].GetComponent<TopDownRigid>());
        }
    }

    public void SetRound(int value)
    {
        if (gameRound + value < 1)
        {
            print($"DownRimit");
            return;
        }
        if (gameRound + value > 20)
        {
            print($"UpRimit");
            return;
        }
        gameRound += value;
        print($"CurrentRound:{gameRound}");
    }

    public void CheckWinPlayer()
    {
        //CheckWinnerPlayer
    }

    public void DrawResult()
    {
        //DrawResult
    }

    public void SelectStage()
    {
        print("StageSelect");
        string selectSceneName = scenesName[Random.Range(0, scenesName.Length)];
        print(selectSceneName);
        Loader.Instance.OnLoad(selectSceneName);
    }

    public void AllAllowPlayerControll()
    {
        foreach (PlayerInput player in playerInfos.Keys)
        {
            player.ActivateInput();
        }
    }

    public void UpdatePlayersCamera()
    {
        foreach (TopDownRigid player in playerInfos.Values)
        {
            player.UpdateCamera();
        }
    }

    public void ResetSpawnPoint()
    {
        spawnPoints.Clear();
    }

    public void RegistSpawnPoint(Transform[] points)
    {
        foreach (Transform point in points)
            spawnPoints.Add(point);
    }

    public void PlayerSpawn()
    {
        print("SpawnPlayer");

        List<Transform> picked = PickAndShuffle(spawnPoints, playerInfos.Count);

        if (picked.Count < playerInfos.Count)
        {
            Debug.LogWarning($"Not enough Spawnpoint  PlayerCount:{playerInfos.Count} / SpawnPointCount:{picked.Count}");
        }

        int index = 0;
        foreach (var pair in playerInfos)
        {
            if (index >= picked.Count) break;

            TopDownRigid player = pair.Value;
            Transform point = picked[index];

            player.Teleport(point.position, point.rotation);

            index++;
        }
    }

    List<Transform> PickAndShuffle(List<Transform> spawnSources, int selectCount)
    {
        if (spawnSources == null || spawnSources.Count == 0 || selectCount <= 0)
            return new List<Transform>();

        int takeCount = Mathf.Min(selectCount, spawnSources.Count);

        //Make Instance
        List<Transform> pool = new List<Transform>(spawnSources);

        //Shuffle
        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }

        //Return Instance
        return pool.GetRange(0, takeCount);
    }
}