using UnityEngine;

public class CmdAttack : ICommand
{
    IGun _gun;
    public CmdAttack(IGun gun) => _gun = gun;
    public void Execute() => _gun.Attack();
}