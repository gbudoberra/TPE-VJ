using System.Collections.Generic;
using UnityEngine;

public class MagSize : PowerUp
{    
    [SerializeField] private int _magSizeIncrease;

    void OnTriggerEnter(Collider other)
    {
        ILife life = other.GetComponent<ILife>();
        if (life != null && other.CompareTag("Player"))
        {
            EventsManager.Instance.UpdateMagSize(_magSizeIncrease);

            _collider.enabled = false;
            foreach (var renderer in _renderer)
                renderer.enabled = false;
            _reactivationTime = 3f;
        }
    }

}