using UnityEngine;

public interface IBullet
{
    float Speed { get; }
    float LifeTime { get; }
    Gun Owner { get; }
    void Travel();
    void SetGunOwner(Gun owner);

    void OnCollisionEnter(Collision collision);
}
