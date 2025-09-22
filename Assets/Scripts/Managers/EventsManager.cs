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

    public event Action<int, int> OnUpdateBulletCount;
    public void UpdateBulletCount(int count, int magSize)
    {
        _bulletText.text = count.ToString() + "/" + magSize.ToString();
    }
}