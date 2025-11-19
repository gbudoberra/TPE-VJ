using UnityEngine;

public interface IGun
{
    BasicBullet BulletPrefab { get; }
    int Damage { get; }
    int MagSize { get; }
    float AttackCooldown { get; }
    float BulletLifeTime { get; }

    void Attack();
    void Reload();
}