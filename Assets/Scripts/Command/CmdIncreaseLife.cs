using UnityEngine;

public class CmdIncrease : ICommand
{
    private ILife _life;
    private int _lifeIncrease;
    public CmdIncrease(ILife life, int lifeIncrease)
    {
        _life = life;
        _lifeIncrease = lifeIncrease;
    }
    public void Execute() => _life?.IncreaseLife(_lifeIncrease);
}