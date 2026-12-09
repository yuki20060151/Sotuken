using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

//ここで管理するもの：ラウンド数, 毎試合勝利プレイヤー判定, ステージの抽選、呼出し, 各プレイヤーの配置
public class GameSettingManager : MonoBehaviour
{
    [SerializeField] string[] scenesName;

    int gameRound;
    List<Transform> spawnPoints = new List<Transform>();
    Dictionary<PlayerInput, TopDownRigid> playerInfos;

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

    public void RegistSpawnPoint(Transform point)
    {
        spawnPoints.Add(point);
    }

    public void PlayerSpawn()
    {
        print("プレイヤーをランダム位置にスポーン");
    }

    List<T> PickUniqueByShuffle<T>(T[] source, int count)
    {
        if (source == null || source.Length == 0 || count <= 0)
            return new List<T>();

        int takeCount = Mathf.Min(count, source.Length);

        // 元の配列を壊さないようにコピーを作成
        List<T> pool = new List<T>(source);

        // Fisher-Yates アルゴリズムでシャッフル
        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }

        // 必要な個数だけ切り出す
        return pool.GetRange(0, takeCount);
    }
}