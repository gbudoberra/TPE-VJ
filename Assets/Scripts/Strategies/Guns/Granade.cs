using UnityEngine;
using UnityEngine.UIElements;

public class Granade : MonoBehaviour
{
    [SerializeField] private float _delay = 3f;
    private float _countdown;
    [SerializeField] private bool _hasExploded;

    [SerializeField] private ParticleSystem _explosion;
    [SerializeField] private float _explosionRadius = 7f;
    [SerializeField] private float _explosionForce = 5000f;
    [SerializeField] private int _explosionDamage = 50;
    void Start()
    {
        _explosion.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        _countdown = _delay;
        _hasExploded = false;
    }

    private void Explode()
    {
        
        _hasExploded = true;
        // _explosion.transform.parent = null;
        // _explosion.transform.position = transform.position;
        ParticleSystem explosion =
            Instantiate(_explosion, transform.position, Quaternion.identity);
        explosion.Play();
        SoundFxManager.Instance.PlayGrenadeSound();
        Destroy(explosion.gameObject, explosion.main.duration);

        Debug.Log("Granade Explosion Started");

        Collider[] colliders = Physics.OverlapSphere(transform.position, _explosionRadius);
        foreach (Collider nearbyObject in colliders)
        {
            Rigidbody rb = nearbyObject.GetComponent<Rigidbody>();
            if(rb != null)
                rb?.AddExplosionForce(_explosionForce, transform.position, _explosionRadius);

            ILife life = nearbyObject.GetComponent<ILife>();
            if (life != null)
                life?.TakeDamage(_explosionDamage);
        }
        Debug.Log("Granade Exploded");
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;

        _countdown = _delay;
        Debug.Log("Granade Explosion Ended");
        Destroy(gameObject, 1f);
    }

    void Update()
    {
        _countdown -= Time.deltaTime;

        if (_countdown <= 0f && !_hasExploded)
        {
            Explode();
        }
    }
}