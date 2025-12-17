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

    [SerializeField] float _damageMultiplier = 1f;
    public float DamageMultiplier => _damageMultiplier;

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
        MagSizeUpdateSubscription();
        DamageUpdateSubscription();
        Debug.Log("Finding Bullet Container");
        _bulletContainer = GameObject.FindGameObjectWithTag("BulletContainer").transform;
    }

    private void MagSizeUpdateSubscription() => EventsManager.Instance.OnUpdateMagSize += OnMagSizeUpdateListener;
    private void OnMagSizeUpdateListener(int magSize)
    {
        _magSize += magSize;
        Debug.Log("Mag size updated: " + _magSize);
        // Reload();
    }

    private void DamageUpdateSubscription() => EventsManager.Instance.OnUpdateBulletDamage += (float damageIncrease) =>
    {
        _damageMultiplier += damageIncrease;
    };
    #endregion
}