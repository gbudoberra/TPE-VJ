using UnityEngine;

public class CmdReload : ICommand
{
    IGun _gun;
    public CmdReload(IGun gun) => _gun = gun;
    public void Execute() => _gun.Reload();
}