using UnityEngine;

public class CmdApplyDamage : ICommand
{
    private ILife _life;
    private int _damage;
    public CmdApplyDamage(ILife life, int damage)
    {
        _life = life;
        _damage = damage;
    }
    public void Execute()
    {
        _life?.TakeDamage(_damage);
    }
}