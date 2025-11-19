using UnityEngine;

public class CharacterPhysicsWalk : MonoBehaviour, IMovable
{
    public float Speed => _speed;
    [SerializeField] private float _speed;

    public Rigidbody Rigidbody => _rigidbody;
    [SerializeField] private Rigidbody _rigidbody;

    private bool isRunning = false;

    private Animator _animator;

    private void Start()
    {
        _animator = GetComponent<Animator>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Move(Vector3 direction)
    {
        if(Input.GetKey(KeyCode.LeftShift))
        {
            _speed = 15f;
            if (!isRunning)
            {
                _animator.SetTrigger("Running");
                isRunning = true;
            }
        }
        else
        {
            _speed = 7f;
            if (isRunning)
            {
                _animator.SetTrigger("Walking");
                isRunning = false;
            }
        }
        // Vector3 dir = transform.forward * direction.z ;
        // _rigidbody.MovePosition(dir * _speed * Time.deltaTime);
        Vector3 worldDirection = transform.TransformDirection(direction);
        Vector3 movement = worldDirection * _speed * Time.deltaTime;
        _rigidbody.MovePosition(_rigidbody.position + movement);
    }
}