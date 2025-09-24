using UnityEngine;

public class Gun : MonoBehaviour, IGun
{
    #region IGUN
    public GameObject BulletPrefab => _bulletPrefab;
    [SerializeField] GameObject _bulletPrefab;
public float Damage => _damage;
    [SerializeField] float _damage;

    public int MagSize => _magSize;
    [SerializeField] int _magSize;

    public float AttackCooldown => _attackCooldown;
    [SerializeField] float _attackCooldown;

    public float BulletLifeTime => _bulletLifeTime;
    [SerializeField] float _bulletLifeTime;

    public virtual void Attack() => Debug.Log("Attack");

    public void Reload()
    {
        _bulletCount = _magSize;
        EventsManager.Instance.UpdateBulletCount(_bulletCount, _magSize);
        SoundFxManager.Instance.PlayReloadSound();
    }
    #endregion

    #region GUN_PROPERTIES
    protected int _bulletCount;
    protected Transform _bulletContainer;
    #endregion

    #region UNITY_EVENTS
    private void Start()
    {
        Reload();
        _bulletContainer = GameObject.FindGameObjectWithTag("BulletContainer").transform;
    }
    #endregion
}