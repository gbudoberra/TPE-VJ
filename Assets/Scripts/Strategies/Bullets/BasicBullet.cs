using UnityEngine;

public class BasicBullet : MonoBehaviour, IBullet
{
    #region IBULLET
    public float Speed => _speed;
    [SerializeField] private float _speed;

    public float LifeTime => _lifeTime;
    [SerializeField] private float _lifeTime;

    public Gun Owner => _owner;
    [SerializeField] private Gun _owner;

    public void Travel() => transform.position += transform.forward * _speed * Time.deltaTime;

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            return;
        ILife life = collision.gameObject.GetComponent<ILife>();
        // life?.TakeDamage(Owner.Damage);
        // Debug.Log("Bullet Collision");
        // Debug.Log(life?.Life);
        EventQueueManager.Instance.AddEventToList(
                new CmdApplyDamage(life, 
                    Mathf.FloorToInt(Owner.Damage * Owner.DamageMultiplier)));

        Die();
    }
    #endregion

    #region UNITY_EVENTS
    void Update()
    {
        Travel();
        _lifeTime -= Time.deltaTime;
        if (_lifeTime <= 0)
            Die();
    }
    #endregion

    #region BULLET_METHODS
    public void Die() => Destroy(gameObject);
    
    public void SetGunOwner(Gun owner) {
        _owner = owner;
        _lifeTime = owner.BulletLifeTime;
    }
    #endregion

}