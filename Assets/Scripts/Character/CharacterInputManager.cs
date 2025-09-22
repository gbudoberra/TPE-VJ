using UnityEngine;

public class CharacterInputManager : MonoBehaviour
{
  #region MOVEMENT_STRATEGIES
  private CharacterWalk _characterWalk;
  private CharacterRun _characterRun;
  #endregion

  #region GUN_PROPERTIES
  private Gun _currentGun;
  #endregion

  #region CHARACTER_PROPERTIES
  private IMovable _movement;
  #endregion

  #region COMMANDS
  private CmdMovement _cmdMoveForward;
  private CmdMovement _cmdMoveBack;
  private CmdMovement _cmdMoveRight;
  private CmdMovement _cmdMoveLeft;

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

  [Header("KEY BINDING - Guns")]
  [SerializeField] private KeyCode _keyFire = KeyCode.Mouse0;
  [SerializeField] private KeyCode _keyReload = KeyCode.R;
  [SerializeField] private KeyCode _keyPistol = KeyCode.Alpha1;
  [SerializeField] private KeyCode _keyShotgun = KeyCode.Alpha2;
  [SerializeField] private KeyCode _keyRifle = KeyCode.Alpha3;
  #endregion

  #region UNITY_EVENTS
  private void Start()
  {
    _characterWalk = GetComponent<CharacterWalk>();
    _characterRun = GetComponent<CharacterRun>();
    _movement = _characterWalk;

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
    if (Input.GetKey(_keyForward)) _movement.Move(Vector3.forward);
    if (Input.GetKey(_keyBack)) _movement.Move(-Vector3.forward);
    if (Input.GetKey(_keyRight)) _movement.Move(Vector3.right);
    if (Input.GetKey(_keyLeft)) _movement.Move(-Vector3.right);

    if (Input.GetKeyDown(_runKey)) _movement = _characterRun;
    if (Input.GetKeyUp(_runKey)) _movement = _characterWalk;

    if (Input.GetKeyDown(_keyFire)) EventQueueManager.Instance.AddEventToList(_cmdAttack);
    if (Input.GetKeyDown(_keyReload)) EventQueueManager.Instance.AddEventToList(_cmdReload);

    if (Input.GetKeyDown(_keyPistol)) SwitchGuns(GunType.Pistol);
    if (Input.GetKeyDown(_keyRifle)) SwitchGuns(GunType.Rifle);
    if (Input.GetKeyDown(_keyShotgun)) SwitchGuns(GunType.Shotgun);

    // rotate player with mouse movement
    transform.Rotate(new Vector3(0, Input.GetAxis("Mouse X"), 0) * 3f);

  }
  #endregion

  private void SwitchGuns(GunType gunType)
  {
      _currentGun?.gameObject.SetActive(false);
      _currentGun = InventoryManager.Instance.EquipGun(gunType);
      _currentGun.gameObject.SetActive(true);

      _cmdAttack = new CmdAttack(_currentGun);
      _cmdReload = new CmdReload(_currentGun);
      _cmdReload.Execute();
    }
}