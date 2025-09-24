using UnityEngine;

public class CharacterLife : MonoBehaviour, ILife
{

    #region ILIFE
    public float Life => _life;
    [SerializeField] private float _life;

    public float MaxLife => _maxLife;
    [SerializeField] private float _maxLife;

    public void Die()
    {
        Debug.Log("Die");
        Destroy(gameObject);
    }

    public void RecoverLife(float ammount)
    {
        _life += ammount;
        if (_life > _maxLife)
            _life = _maxLife;
    }

    public void TakeDamage(float damage)
    {
        Debug.Log("Take Damage");
        _life -= damage;
        if (_life <= 0)
            Die();
    }
    #endregion

    #region UNITY_EVENTS
    private void Start()
    {
        _life = _maxLife;
    }

    private void OnDestroy()
    {
        if (tag.Equals("Player"))
            EventsManager.Instance.ActionGameOver(false);
        if (tag.Equals("Enemy"))
            EventsManager.Instance.ActionGameOver(true);
    }
    #endregion
    }