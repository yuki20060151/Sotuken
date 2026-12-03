using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

//ここで管理するもの：ラウンド数, 毎試合勝利プレイヤー判定, ステージの抽選、呼出し, 各プレイヤーの配置
public class GameSettingManager : MonoBehaviour
{
    int gameRound;
    PlayerInput[] playerInputs;
    Dictionary<PlayerInput, TopDownRigid> playerInfos;

    void Awake()
    {
        DontDestroyOnLoad(this);
        gameRound = 0;
    }

    public void AddPlayerInfo(PlayerInput[] infos)
    {
        playerInputs = infos;
        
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

    }

    public void AllAllowPlayerControll()
    {
        foreach (PlayerInput player in playerInputs)
        {
            player.DeactivateInput();
        }
    }

    public void 
}