using UnityEngine;

public interface ILife
{
    int Life { get; }
    int MaxLife { get; }

    void TakeDamage(int damage);
    void RecoverLife(int ammount);
    void IncreaseLife(int ammount);
    void Die();
}