using UnityEngine;

public class ThrowGranade : MonoBehaviour, IThrow
{
    [SerializeField] private Granade _granadePrefab;
    [SerializeField] private float _throwForce = 10f;

    public Granade GranadePrefab => _granadePrefab;
    public float ThrowForce => _throwForce;

    private FactorySpawner<Granade> _granadeFactory = new FactorySpawner<Granade>();

    public void Throw()
    {
        Granade granade = _granadeFactory.Fabricate(_granadePrefab, transform.position + transform.forward, transform.rotation);
        Rigidbody rb = granade.GetComponent<Rigidbody>();
        rb?.AddForce(transform.forward * _throwForce, ForceMode.VelocityChange);
        EventsManager.Instance.ActionGrenadeThrown();
    }
}