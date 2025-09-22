using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))] //TODO: capaz hay que cambiar por un SphereCollider o la forma que use :)
public class MediKit : MonoBehaviour
{
    [SerializeField] private GameObject _explosionEffectPrefab;
    [SerializeField] private Collider _collider;
    [SerializeField] private float _lifeAmmount;
    [SerializeField] private float _reactivationTime;
    [SerializeField] private MeshRenderer[] _renderer; //TODO: asignarlo a mano

    void Start()
    {
        _collider = GetComponent<Collider>();
        _renderer = GetComponentsInChildren<MeshRenderer>();
    }

    void Update()
    {
        ReactivationTimer();
    }

    void ReactivationTimer()
    {
        if (_reactivationTime <= 0) return;
        _reactivationTime -= Time.deltaTime;
        if (_reactivationTime <= 0)
        {
            _collider.enabled = true;
            foreach (var renderer in _renderer)
                renderer.enabled = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        ILife life = other.GetComponent<ILife>();
        if (life != null)
        {
            // life.RecoverLife(_lifeAmmount);
            EventQueueManager.Instance.AddEventToList(new CmdRecoverLife(life, _lifeAmmount));

            //TODO: // Instantiate(_explosionEffectPrefab, transform.position, Quaternion.identity);
            _collider.enabled = false;
            foreach (var renderer in _renderer)
                renderer.enabled = false;
            _reactivationTime = 3f;
        }
    }

}