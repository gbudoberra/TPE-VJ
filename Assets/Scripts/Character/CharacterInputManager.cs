using UnityEngine;

public enum WalkingStatus
{
    Idle,
    Walking,
    Running
}

public class CharacterInputManager : MonoBehaviour
{
    #region ANIMATOR
    private const string WALKING_ANIMATION = "Walking";
    private const string RUNNING_ANIMATION = "Running";
    private const string IDLE_ANIMATION = "Idle";
    private Animator _animator;
    private WalkingStatus _walkingStatus = WalkingStatus.Idle;

    #endregion

    #region MOVEMENT_STRATEGIES
    private CharacterWalk _characterWalk;
    private CharacterRun _characterRun;
    private CharacterJump _characterJump;
    private CharacterPhysicsWalk _characterPhysicsWalk;
    #endregion

    #region GUN_PROPERTIES
    private Gun _currentGun;
    #endregion

    #region CHARACTER_PROPERTIES
    private IMovable _movement;
    #endregion

    #region COMMANDS

    private CmdAttack _cmdAttack;
    private CmdReload _cmdReload;
    #endregion

    #region UNITY_EVENTS
    [Header("KEY BINDING - MOVEMENT")]
    [SerializeField] private KeyCode _keyForward = KeyCode.W;
    [SerializeField] private KeyCode _keyBack = KeyCode.S;
    [SerializeField] private KeyCode _keyRight = KeyCode.D;
    [SerializeField] private KeyCode _keyLeft = KeyCode.A;
    [SerializeField] private KeyCode _runKey = KeyCode.LeftShift;
    [SerializeField] private KeyCode _jumpKey = KeyCode.Space;

    [Header("KEY BINDING - Guns")]
    [SerializeField] private KeyCode _keyFire = KeyCode.Mouse0;
    [SerializeField] private KeyCode _keyReload = KeyCode.R;
    [SerializeField] private KeyCode _keyPistol = KeyCode.Alpha1;
    [SerializeField] private KeyCode _keyShotgun = KeyCode.Alpha2;
    [SerializeField] private KeyCode _keyRifle = KeyCode.Alpha3;
    [SerializeField] private KeyCode _keyRayGun = KeyCode.Alpha4;
    #endregion

    #region UNITY_EVENTS
    private void Start()
    {
        _animator = GetComponent<Animator>();
        _characterWalk = GetComponent<CharacterWalk>();
        _characterRun = GetComponent<CharacterRun>();
        _characterJump = GetComponent<CharacterJump>();
        _characterPhysicsWalk = GetComponent<CharacterPhysicsWalk>();
        // _movement = _characterWalk;
        _movement = _characterPhysicsWalk;

        SwitchGuns(GunType.Pistol);

        // _cmdMoveForward = new CmdMovement(_movement, Vector3.forward);
        // _cmdMoveBack = new CmdMovement(_movement, -Vector3.forward);
        // _cmdMoveRight = new CmdMovement(_movement, Vector3.right);
        // _cmdMoveLeft = new CmdMovement(_movement, -Vector3.right);

        _cmdAttack = new CmdAttack(_currentGun);
        _cmdReload = new CmdReload(_currentGun);

    }

    private void Update()
    {
        bool forward = Input.GetKey(_keyForward);
        bool back = Input.GetKey(_keyBack);
        bool right = Input.GetKey(_keyRight);
        bool left = Input.GetKey(_keyLeft);
        bool running = Input.GetKey(_runKey);
        bool jumping = Input.GetKeyDown(_jumpKey);

        if (forward) _movement.Move(Vector3.forward);
        if (back) _movement.Move(-Vector3.forward);
        if (right) _movement.Move(Vector3.right);
        if (left) _movement.Move(-Vector3.right);

        if (jumping) {
            _characterJump.Jump();}

        // if (running) _movement = _characterRun;
        // else _movement = _characterWalk;

        if (!forward && !back && !right && !left)
        {
            if(_walkingStatus != WalkingStatus.Idle){
                _walkingStatus = WalkingStatus.Idle;
                _animator.SetTrigger(IDLE_ANIMATION);
            }
        }
        else
        {
            _walkingStatus = WalkingStatus.Running;
        }
        // else if (running && _walkingStatus != WalkingStatus.Running)
        // {
        //     _walkingStatus = WalkingStatus.Running;
        //     Debug.Log("Set Running");
        //     _animator.SetTrigger(RUNNING_ANIMATION);
        // }
        // else if (!running && _walkingStatus != WalkingStatus.Walking)
        // {
        //     _walkingStatus = WalkingStatus.Walking;
        //     Debug.Log("set Walking");
        //     _animator.SetTrigger(WALKING_ANIMATION);
        // }

        if (Input.GetKeyDown(_keyFire)) EventQueueManager.Instance.AddEventToList(_cmdAttack);
        if (Input.GetKeyDown(_keyReload)) EventQueueManager.Instance.AddEventToList(_cmdReload);

        if (Input.GetKeyDown(_keyPistol)) SwitchGuns(GunType.Pistol);
        if (Input.GetKeyDown(_keyRifle)) SwitchGuns(GunType.Rifle);
        if (Input.GetKeyDown(_keyShotgun)) SwitchGuns(GunType.Shotgun);
        if (Input.GetKeyDown(_keyRayGun)) SwitchGuns(GunType.RayGun);

        // TODO: DEBUG DEATH
        // if (Input.GetKeyDown(KeyCode.K))
        // {
        //     GetComponent<CharacterLife>().TakeDamage(9999);
        // }

        // rotate player with mouse movement
        transform.Rotate(new Vector3(0, Input.GetAxis("Mouse X"), 0) * 3f);

    }
    #endregion

    private void SwitchGuns(GunType gunType)
    {
        Gun newGun = InventoryManager.Instance.EquipGun(gunType);
        if(newGun != null)
        {
            _currentGun?.gameObject.SetActive(false);
            _currentGun = newGun;
            _currentGun?.gameObject.SetActive(true);
        }

        _cmdAttack = new CmdAttack(_currentGun);
        _cmdReload = new CmdReload(_currentGun);
        _cmdReload.Execute();
    }
}