using UnityEngine;

public interface ILife
{
    float Life { get; }
    float MaxLife { get; }

    void TakeDamage(float damage);
    void RecoverLife(float ammount);
    void Die();
}