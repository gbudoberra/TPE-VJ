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

    public event Action<int> OnPlayerLifeUpdate;
    public void ActionPlayerLifeUpdate(int _life)
    {
        if(OnPlayerLifeUpdate != null) OnPlayerLifeUpdate(_life);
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
}