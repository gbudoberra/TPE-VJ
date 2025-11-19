using UnityEngine;

public class CmdRecoverLife : ICommand
{
    private ILife _life;
    private int _lifeRecovery;
    public CmdRecoverLife(ILife life, int lifeRecovery)
    {
        _life = life;
        _lifeRecovery = lifeRecovery;
    }
    public void Execute() => _life?.RecoverLife(_lifeRecovery);
}