using UnityEngine;

public class SetRounder : MonoBehaviour, IDamageable
{
    [SerializeField] bool roundUp = true;

    GameSettingManager gsm;

    void Awake()
    {
        gsm = FindAnyObjectByType<GameSettingManager>();
    }

    public void Action()
    {
        if (roundUp)
        {
            gsm.SetRound(1);
        }
        else
        {
            gsm.SetRound(-1);
        }
    }
}