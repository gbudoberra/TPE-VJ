using UnityEngine;

public class EnemyMovementManager : MonoBehaviour
{
    [SerializeField] private Transform _target;

    private void Update()
    {
        float distance = Vector3.Distance(transform.position, _target.position);
        Vector3 direction = _target.position - transform.position;
        Debug.DrawRay(transform.position, direction, Color.red);
        Quaternion lookAtTarget;
        if (distance < 0.1f)
        {
            lookAtTarget = Quaternion.LookRotation(direction);
        }
        else
        {
            // TODO: random patrol when no target in range
            lookAtTarget = Quaternion.LookRotation(direction);
        }

        transform.rotation = Quaternion.Slerp(transform.rotation, lookAtTarget, Time.deltaTime * 2f);

    }
}