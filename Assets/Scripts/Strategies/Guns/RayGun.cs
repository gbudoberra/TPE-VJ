using UnityEngine;

public class RayGun : Gun
{
    [SerializeField] private float _rayLength = 50f;
    [SerializeField] private int _raycastDamage = 25;
    [SerializeField] private ParticleSystem _sparkles;
    [SerializeField] public Color GunColor = Color.cyan;
    [SerializeField] private LineRenderer _laserLineRenderer;

    void Start()
    {
        if (_laserLineRenderer != null)
        {
            _laserLineRenderer.startColor = GunColor;
            _laserLineRenderer.endColor = GunColor;
            _laserLineRenderer.enabled = false;
        }
        _sparkles.Clear();
        _sparkles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Attack();
        }
        if (!Input.GetMouseButton(0))
        {
            Debug.Log("OFF");
            _laserLineRenderer.enabled = false;
            // _sparkles.Clear();
            _sparkles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        if (Input.GetMouseButtonDown(0))
        {
            SoundFxManager.Instance.PlayShotSound(GunType.RayGun);   
        }else if(Input.GetMouseButtonUp(0))
        {
            SoundFxManager.Instance.StopRayGunSound();
        }
    }

    public override void Attack()
    {
        RaycastHit hitInfo;

        Ray ray = new Ray(transform.position, transform.forward);
        Vector3 start = transform.position;
        Vector3 end = start + transform.forward * _rayLength;
        if (Physics.Raycast(ray, out hitInfo, _rayLength))
        {
            end =  hitInfo.point;
            ILife damageable = hitInfo.collider.GetComponent<ILife>();
            if (damageable != null)
            {
                damageable.TakeDamage(_raycastDamage);
            }

        
            _sparkles.transform.position = end;
            _sparkles.transform.rotation = Quaternion.LookRotation(hitInfo.normal);
            _sparkles.Play();
            // Debug.Log("SPARKLES");
        }
        else
        {
            Debug.Log("OFF");
            // _sparkles.Clear();
            _sparkles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        

        StartCoroutine(ShowLaser(start, end));
    }

    private System.Collections.IEnumerator ShowLaser(Vector3 start, Vector3 end)
    {
        _laserLineRenderer.SetPosition(0, start);
        _laserLineRenderer.SetPosition(1, end);
        _laserLineRenderer.enabled = true;
        yield return new WaitForSeconds(0.1f);
        
    }
}