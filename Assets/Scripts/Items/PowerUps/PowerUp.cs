using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PowerUp : MonoBehaviour
{
    [SerializeField] protected float _reactivationTime;
    [SerializeField] protected Collider _collider;
    [SerializeField] protected MeshRenderer[] _renderer;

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
            PowerUpsSpawnerManager.Instance.ResetPowerUp(this.gameObject.transform.parent.gameObject);
        }
    }
}