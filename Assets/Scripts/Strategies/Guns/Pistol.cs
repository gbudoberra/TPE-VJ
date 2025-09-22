using UnityEngine;

public class Pistol : Gun
{
    public override void Attack()
    {
        base.Attack();

        if (_bulletCount > 0)
        {
            Debug.Log("Pistol Shot");
            GameObject bullet = Instantiate(BulletPrefab,
                transform.position,
                transform.rotation,
                _bulletContainer);
            bullet.name = "Pistol Bullet";
            bullet.GetComponent<BasicBullet>().SetGunOwner(this);
            _bulletCount--;
            EventsManager.Instance.UpdateBulletCount(_bulletCount, MagSize);
            SoundFxManager.Instance.PlayShotSound(GunType.Pistol);
        }
    }
}