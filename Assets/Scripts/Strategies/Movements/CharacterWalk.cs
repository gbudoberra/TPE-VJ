using UnityEngine;

public class CharacterWalk : MonoBehaviour, IMovable
{
    public float Speed => _speed;
    [SerializeField] private float _speed;

    public void Move(Vector3 direction)
    {
        Vector3 worldDirection = transform.TransformDirection(direction);
        transform.position += worldDirection * _speed * Time.deltaTime;
    }
}