using UnityEngine;

public interface IGun
{
    GameObject BulletPrefab { get; }
    float Damage { get; }
    int MagSize { get; }
    float AttackCooldown { get; }
    float BulletLifeTime { get; }

    void Attack();
    void Reload();
}