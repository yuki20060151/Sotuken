using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

//ここで管理するもの：ラウンド数, 毎試合勝利プレイヤー判定, ステージの抽選、呼出し, 各プレイヤーの配置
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
        if(gameRound + value < 1)
        {
            print($"これ以上は下げられない");
            return;
        }
        if(gameRound + value > 20)
        {
            print($"これ以上は上げられない");
            return;
        }
        gameRound += value;
        print($"ラウンド数{gameRound}");
    }

    public void CheckWinPlayer()
    {
        //順番にプレイヤーの勝利数を確認していく
    }

    public void SelectStage()
    {
        print("ステージ選ぶ");
        string selectSceneName = scenesName[Random.Range(0,scenesName.Length)];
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

    public void RegistSpawnPoint(Transform point)
    {
        spawnPoints.Add(point);
    }

    public void PlayerSpawn()
    {
        print("プレイヤーをランダム位置にスポーン");

        List<Transform> picked = PickUniqueByShuffle(spawnPoints, playerInfos.Count);

        if (picked.Count < playerInfos.Count)
        {
            Debug.LogWarning($"スポーンポイントが不足しています。必要:{playerInfos.Count} / 実際:{picked.Count}");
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

    private List<T> PickUniqueByShuffle<T>(IReadOnlyList<T> source, int count)
    {
        if (source == null || source.Count == 0 || count <= 0)
            return new List<T>();

        int takeCount = Mathf.Min(count, source.Count);
        List<T> pool = new List<T>(source);

        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }

        return pool.GetRange(0, takeCount);
    }
}