using UnityEngine;

public enum ZombieStatus
{
    Idle,
    Walking,
    Running,
    Attacking
}

public class ZombieMovementManager : MonoBehaviour
{
    #region ANIMATOR
    private const string WALKING_ANIMATION = "Walking";
    private const string RUNNING_ANIMATION = "Running";
    private const string IDLE_ANIMATION = "Idle";
    private const string ATTACKING_ANIMATION = "Attack";
    private Animator _animator;
    private ZombieStatus _zombieStatus = ZombieStatus.Idle;
    #endregion

    private Transform _player;
    private bool _isCollidingWithPlayer = false;
    private bool _isAttacking = false;

    #region MOVEMENT
    [SerializeField] private float _detectionRange = 20f;
    [SerializeField] private float _attackRange = 2f;
    [SerializeField] private int _zombieDamage = 10;

    private CharacterWalk _characterWalk;
    private CharacterRun _characterRun;
    private IMovable _movement;
    #endregion

    private ILife _life;

    private float _rotateTimer;

    private void Start()
    {
        _animator = GetComponent<Animator>();
        _characterWalk = GetComponent<CharacterWalk>();
        _characterRun = GetComponent<CharacterRun>();

        _movement = _characterWalk;
        _life = GetComponent<ILife>();

        _rotateTimer = Random.Range(1f, 2f);
        _player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        if (_life.Life <= 0) return;
        if (_player == null) return;

        if (_isCollidingWithPlayer)
        {
            if (!_isAttacking) StartCoroutine(AttackLoop());
            return;
        }

        float distance = Vector3.Distance(transform.position, _player.position);

        if (distance <= _detectionRange && !_isCollidingWithPlayer)
        {
            // Debug.Log("ZOMBIEChasing Player");
            if (_zombieStatus != ZombieStatus.Running)
            {
                // Debug.Log("ZOMBIESet Running");
                _zombieStatus = ZombieStatus.Running;
                _movement = _characterRun;
                _animator.SetTrigger(RUNNING_ANIMATION);
            }

            Vector3 dir = (_player.position - transform.position).normalized;
            _movement.Move(dir);
            transform.LookAt(_player);
            return;
        }
        else
        {
            // Debug.Log("ZOMBIEWandering");
            HandleWandering();
        }
    }

    private void HandleChasing()
    {
        _movement = _characterRun;
        Vector3 direction = (_player.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);

        _movement.Move(Vector3.forward);
        if (_zombieStatus != ZombieStatus.Running)
        {
            _zombieStatus = ZombieStatus.Running;
            // Debug.Log("Set Running");
            _animator.SetTrigger(RUNNING_ANIMATION);
        }
    }

    private void HandleWandering()
    {
        _rotateTimer -= Time.deltaTime;

        if (_rotateTimer <= 0f)
        {
            // Debug.Log("ZOMBIENew Rotation");
            float randomRotation = Random.Range(-180f, 180f);
            transform.Rotate(0f, randomRotation, 0f);
            _rotateTimer = Random.Range(1f, 2f);
        }

        _movement.Move(Vector3.forward);
        if (_zombieStatus != ZombieStatus.Walking)
        {
            _zombieStatus = ZombieStatus.Walking;
            // Debug.Log("ZOMBIE ---Set Walking");
            _animator.SetTrigger(WALKING_ANIMATION);
        }
    }

    private System.Collections.IEnumerator AttackLoop()
    {
        _isAttacking = true;
        while (_isCollidingWithPlayer)
        {
            ILife damageable = _player.GetComponent<ILife>();
            if (damageable != null)
            {
                if(damageable.Life <=0) yield return null;
                damageable.TakeDamage(_zombieDamage);
            }
            // Debug.Log("ZOMBIE ---Attacking Player");
            if(_zombieStatus != ZombieStatus.Attacking)
            {
                // Debug.Log("ZOMBIE ---Set Attacking");
                _zombieStatus = ZombieStatus.Attacking;
                _animator.SetTrigger(ATTACKING_ANIMATION);
            }
            yield return new WaitForSeconds(1.0f); // Attack interval
            _zombieStatus = ZombieStatus.Idle;
        }
        _isAttacking = false;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _isCollidingWithPlayer = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _isCollidingWithPlayer = false;
            // Debug.Log("ZOMBIE ---Set Running After Attack");
            _zombieStatus = ZombieStatus.Running;
            _animator.SetTrigger(RUNNING_ANIMATION);
        }
    }
}
