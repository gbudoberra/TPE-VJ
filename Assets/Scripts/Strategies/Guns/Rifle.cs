using UnityEngine;

public class Rifle : Gun
{
    [SerializeField] private int _bulletPerShot = 5;

    public override void Attack()
    {
        base.Attack();

        if (_bulletCount > 0)
        {
            
            Vector3 localForward = transform.TransformDirection(Vector3.forward);
            GameObject bullet = Instantiate(BulletPrefab,
                transform.position + localForward * .5f,
                transform.rotation,
                _bulletContainer);
            bullet.name = "Rifle Bullet";
            bullet.GetComponent<BasicBullet>().SetGunOwner(this);
            _bulletCount--;
            EventsManager.Instance.UpdateBulletCount(_bulletCount, MagSize);
            SoundFxManager.Instance.PlayShotSound(GunType.Rifle);
        }
    }
}