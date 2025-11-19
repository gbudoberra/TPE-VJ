using UnityEngine;

public class Pistol : Gun
{
    public override void Attack()
    {
        base.Attack();

        if (_bulletCount > 0)
        {
            // Debug.Log("Pistol Shot");
            // GameObject bullet = Instantiate(BulletPrefab,
            //     transform.position,
            //     transform.rotation,
            //     _bulletContainer);

            BasicBullet bullet = _bulletFactory.Fabricate(
                BulletPrefab, 
                transform, 
                _bulletContainer);
            bullet.name = "Pistol Bullet";
            bullet.GetComponent<BasicBullet>().SetGunOwner(this);
            _bulletCount--;
            EventsManager.Instance.UpdateBulletCount(_bulletCount, MagSize);
            SoundFxManager.Instance.PlayShotSound(GunType.Pistol);
            MuzzleFlash.Clear();
            MuzzleFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            MuzzleFlash.Play();
        }
    }
}