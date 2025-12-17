using System.Collections.Generic;
using UnityEngine;

public class RayGunPowerUp : PowerUp
{    

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EventsManager.Instance.ActionRayGunEnabled();
            _collider.enabled = false;
                foreach (var renderer in _renderer)
                    renderer.enabled = false;
        }
    }

}