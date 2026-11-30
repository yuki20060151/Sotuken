using UnityEngine;

public class GameSettingManager : MonoBehaviour
{
    int gameRound;

    void Awake()
    {
        gameRound = 0;
    }

    public void SetRound(int value)
    {
        if(gameRound + value < 1)
        {
            print($"‚±‚êˆÈã‚Í‰º‚°‚ç‚ê‚È‚¢");
            return;
        }
        if(gameRound + value > 20)
        {
            print($"‚±‚êˆÈã‚Íã‚°‚ç‚ê‚È‚¢");
            return;
        }
        gameRound += value;
        print($"ƒ‰ƒEƒ“ƒh”{gameRound}");
    }
}