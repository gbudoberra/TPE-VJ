using System.Collections.Generic;
using UnityEngine;

public class HealthSize : PowerUp
{    
    [SerializeField] private int _lifeAmmount;

    void OnTriggerEnter(Collider other)
    {
        ILife life = other.GetComponent<ILife>();
        if (life != null && other.CompareTag("Player"))
        {
            EventsManager.Instance.ActionPlayerLifeSizeUpdate(_lifeAmmount);

            _collider.enabled = false;
            foreach (var renderer in _renderer)
                renderer.enabled = false;
            _reactivationTime = 3f;
        }
    }

}