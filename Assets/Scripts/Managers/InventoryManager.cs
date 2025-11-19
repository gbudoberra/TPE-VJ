using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum GunType
{
    Pistol,
    Shotgun,
    Rifle,
    RayGun
}

public class InventoryManager : MonoBehaviour
{
    #region SINGLETON
    static public InventoryManager Instance;
    private int _score = 0;

    private void Start()
    {
        ScoreUpdateSubscription();
    }

    private void Awake()
    {
        if (Instance != null) Destroy(Instance);
        Instance = this;

        GunFabrication();
        SetOffGuns();
        _lockedGuns[0].enabled = false;
        // TODO: ONY FOR DEBUG
        // _lockedGuns[1].enabled = false;
        // _lockedGuns[2].enabled = false;
        _lockedGuns[3].enabled = false;
        EquipGun(GunType.Pistol);
    }
    #endregion

    #region GUNS_MANAGER
    [SerializeField] private List<Gun> _gunPrefabs;
    [SerializeField] private Transform _playerTransform;
    [SerializeField] private Vector3 _gunOffset;  //TODO: adjust offset in inspector

    private FactorySpawner<Gun> _gunFactory = new FactorySpawner<Gun>();
    [SerializeField] private List<Gun> _guns;
    [SerializeField] private List<Image> _gunsIcons;
    [SerializeField] private List<Image> _lockedGuns;
    public Gun EquipGun(GunType gunType)
    {
        if (_lockedGuns[(int)gunType].enabled) return null;
        SetOffGuns();
        Gun gunToEquip = _guns[(int)gunType];
        Image gunIcon = _gunsIcons[(int)gunType];
        gunToEquip.gameObject.SetActive(true);
        gunIcon.enabled = true;
        return gunToEquip;
    }

    private void SetOffGuns()
    {
        foreach (Gun gun in _guns)
        {
            gun.gameObject.SetActive(false);
        }
        foreach (Image icon in _gunsIcons)
        {
            icon.enabled = false;
        }

    }
    #endregion

    private void ScoreUpdateSubscription() => EventsManager.Instance.OnScoreUpdate += OnScoreUpdateListener;
    private void OnScoreUpdateListener(int score)
    {
        _score += score;
        if (_score>=300) {
            _lockedGuns[3].enabled = false;
        }
        else if (_score >= 200)
        {
            _lockedGuns[2].enabled = false;
        }
        else if (_score >=100)
        {
            _lockedGuns[1].enabled = false;
        } 
    }

    private void GunFabrication()
    {
        foreach (Gun gunPrefab in _gunPrefabs)
        {
            Gun gun = _gunFactory.Fabricate(gunPrefab, _playerTransform, _playerTransform);
            gun.transform.localPosition = _gunOffset;
            gun.gameObject.SetActive(false);
            _guns.Add(gun);
        }
    }
}