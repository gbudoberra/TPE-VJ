using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum GunType
{
    Pistol,
    Shotgun,
    Rifle
}

public class InventoryManager : MonoBehaviour
{
    #region SINGLETON
    static public InventoryManager Instance;

    private void Awake()
    {
        if (Instance != null) Destroy(Instance);
        Instance = this;
    }
    #endregion

    #region GUNS_MANAGER
    [SerializeField] private List<Gun> _guns;
    [SerializeField] private List<Image> _gunsIcons;
    public Gun EquipGun(GunType gunType)
    {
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

    void Start()
    {
        SetOffGuns();
        EquipGun(GunType.Pistol);
    }
}