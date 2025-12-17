using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;

public class MediKit : PowerUp
{    
    [SerializeField] private int _lifeAmmount;

    void OnTriggerEnter(Collider other)
    {
        ILife life = other.GetComponent<ILife>();
        if (life != null && other.CompareTag("Player"))
        {
            life.RecoverLife(_lifeAmmount);
            
            _collider.enabled = false;
            foreach (var renderer in _renderer)
                renderer.enabled = false;
            _reactivationTime = 3f;
        }
    }

}