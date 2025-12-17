using System;
using TMPro;
using UnityEngine;

public class EventsManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _bulletText;
    #region SINGLETON

    static public EventsManager Instance;

    private void Awake()
    {
        if (Instance != null) Destroy(Instance);
        Instance = this;
    }
    #endregion

    #region GAME_OVER
    public event Action<bool> OnGameOver;
    public void ActionGameOver(bool _isVictory)
    {
        if(OnGameOver != null) OnGameOver(_isVictory);
    }
    #endregion

    #region SCORE
    public event Action<int> OnScoreUpdate;
    public void ActionScoreUpdate(int _score)
    {
        if(OnScoreUpdate != null) OnScoreUpdate(_score);
    }

    public event Action OnEnemyKilled;
    public void ActionEnemyKilled()
    {
        if(OnEnemyKilled != null) OnEnemyKilled();
    }

    public event Action OnGrenadeThrown;
    public void ActionGrenadeThrown()
    {
        if(OnGrenadeThrown != null) OnGrenadeThrown();
    }

    public event Action OnRayGunEnabled;
    public void ActionRayGunEnabled()
    {
        if(OnRayGunEnabled != null) OnRayGunEnabled();
    }

    public event Action<int> OnPlayerLifeUpdate;
    public void ActionPlayerLifeUpdate(int _life)
    {
        if(OnPlayerLifeUpdate != null) OnPlayerLifeUpdate(_life);
    }

    public event Action<int> OnHealed;
    public void ActionHealed(int _life)
    {
        if(OnHealed != null) OnHealed(_life);
    }

    public event Action<int> OnPlayerLifeSizeUpdate;
    public void ActionPlayerLifeSizeUpdate(int _lifeSize)
    {
        if(OnPlayerLifeSizeUpdate != null) OnPlayerLifeSizeUpdate(_lifeSize);
    }

    #endregion

    public event Action<int, int> OnUpdateBulletCount;
    public void UpdateBulletCount(int count, int magSize)
    {
        if (magSize == 0)
        {
            _bulletText.text = "∞/∞";
        }
        else _bulletText.text = count.ToString() + "/" + magSize.ToString();
    }

    public event Action<int> OnUpdateMagSize;
    public void UpdateMagSize(int magSize)
    {
        if(OnUpdateMagSize != null) OnUpdateMagSize(magSize);
    }

    public event Action<float> OnUpdateBulletDamage;
    public void UpdateBulletDamage(float damage)
    {
        if(OnUpdateBulletDamage != null) OnUpdateBulletDamage(damage);  
    }
    public event Action<int, int> OnZombieWaveStarted;
    public void ZombieWaveStarted(int waveNumber, int zombiesLeft)
    {
        if(OnZombieWaveStarted != null) OnZombieWaveStarted(waveNumber, zombiesLeft);
    }
}