using UnityEngine;

public class Gun : MonoBehaviour, IGun
{
    #region IGUN
    public BasicBullet BulletPrefab => _bulletPrefab;
    [SerializeField] BasicBullet _bulletPrefab;
    [SerializeField] ParticleSystem _muzzleFlash;
    public ParticleSystem MuzzleFlash => _muzzleFlash;
    public int Damage => _damage;
    [SerializeField] int _damage;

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

    protected FactorySpawner<BasicBullet> _bulletFactory = new FactorySpawner<BasicBullet>();

    #region UNITY_EVENTS
    private void Start()
    {
        MuzzleFlash.Clear();
        MuzzleFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        Reload();
        _bulletContainer = GameObject.FindGameObjectWithTag("BulletContainer").transform;
    }
    #endregion
}