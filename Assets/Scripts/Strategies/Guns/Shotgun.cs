using UnityEngine;

public class Shotgun : Gun
{
    [SerializeField] private int _bulletPerShell = 10;

    public override void Attack()
    {
        base.Attack();

        if (_bulletCount > 0)
        {
            for (int i = 0; i < _bulletPerShell; i++)
            {
                BasicBullet bullet = Instantiate(BulletPrefab,
                    transform.position + Random.insideUnitSphere * 1f,
                    transform.rotation,
                    _bulletContainer);
                bullet.name = "ShotGunBullet";
                bullet.GetComponent<BasicBullet>().SetGunOwner(this);
            }
            _bulletCount--;
            EventsManager.Instance.UpdateBulletCount(_bulletCount, MagSize);
            SoundFxManager.Instance.PlayShotSound(GunType.Shotgun);
            MuzzleFlash.Clear();
            MuzzleFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            MuzzleFlash.Play();
        }
    }
}