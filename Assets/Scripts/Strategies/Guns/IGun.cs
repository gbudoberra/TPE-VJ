using UnityEngine;

public interface IGun
{
    GameObject BulletPrefab { get; }
    float Damage { get; }
    int MagSize { get; }
    float AttackCooldown { get; }

    void Attack();
    void Reload();
}