using UnityEngine;

public class CmdRecoverLife : ICommand
{
    private ILife _life;
    private float _lifeRecovery;
    public CmdRecoverLife(ILife life, float lifeRecovery)
    {
        _life = life;
        _lifeRecovery = lifeRecovery;
    }
    public void Execute() => _life?.RecoverLife(_lifeRecovery);
}