using UnityEngine;

public class CharacterLife : MonoBehaviour, ILife
{

    #region ILIFE
    public int Life => _life;
    [SerializeField] private int _life;

    public int MaxLife => _maxLife;
    [SerializeField] private int _maxLife;

    private bool _isAlive = true;

    private Animator _animator;

    public void Die()
    {
        _isAlive = false;
        Debug.Log("Die");
        _animator.SetTrigger("Death");
         if (tag.Equals("Player"))
            EventsManager.Instance.ActionGameOver(false);
        else {
            EventsManager.Instance.ActionScoreUpdate(100);
            EventsManager.Instance.ActionEnemyKilled();
            Destroy(gameObject, 2f);
        }
    }

    public void RecoverLife(int ammount)
    {
        _life += ammount;
        if (_life > _maxLife)
            _life = _maxLife;
        if (tag.Equals("Player"))
        EventsManager.Instance.ActionPlayerLifeUpdate(_life);
        EventsManager.Instance.ActionHealed(_life);
    }

    public void IncreaseLife(int ammount)
    {
        _maxLife += ammount;
        _life += ammount;
        if (tag.Equals("Player"))
        EventsManager.Instance.ActionPlayerLifeUpdate(_life);
    }

    public void TakeDamage(int damage)
    {
        // Debug.Log("Take Damage: " + _life);
        _life -= damage;
        if (tag.Equals("Player"))
        EventsManager.Instance.ActionPlayerLifeUpdate(_life);
        if (_life <= 0 && _isAlive)
            Die();
    }
    #endregion

    #region UNITY_EVENTS
    private void Start()
    {
        _life = _maxLife;
        // EventsManager.Instance.ActionPlayerLifeUpdate(_life);
        _animator = GetComponent<Animator>();
        OnPlayerLifeSizeUpdateSubscription();
    }

    private void OnPlayerLifeSizeUpdateSubscription() => EventsManager.Instance.OnPlayerLifeSizeUpdate += IncreaseLife;
    #endregion
    }