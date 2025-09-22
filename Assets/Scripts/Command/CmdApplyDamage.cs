using UnityEngine;

public class CmdApplyDamage : ICommand
{
    private ILife _life;
    private float _damage;
    public CmdApplyDamage(ILife life, float damage)
    {
        _life = life;
        _damage = damage;
    }
    public void Execute()
    {
        _life?.TakeDamage(_damage);
    }
}