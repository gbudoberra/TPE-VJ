using System.Collections.Generic;
using UnityEngine;

public class BulletDmg : PowerUp
{    
    [SerializeField] private float _bulletDmgIncrease;

    void OnTriggerEnter(Collider other)
    {
        ILife life = other.GetComponent<ILife>();
        if (life != null)
        {
            EventsManager.Instance.UpdateBulletDamage(_bulletDmgIncrease);
            _collider.enabled = false;
            foreach (var renderer in _renderer)
                renderer.enabled = false;
            _reactivationTime = 3f;
        }
    }

}