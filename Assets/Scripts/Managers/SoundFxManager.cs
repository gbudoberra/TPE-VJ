using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundFxManager : MonoBehaviour
{

     #region SINGLETON

    static public SoundFxManager Instance;

    private void Awake()
    {
        if (Instance != null) Destroy(Instance);
        Instance = this;
    }
    #endregion

    private AudioSource _audioSource;
    [SerializeField] private AudioClip _backgroundMusic;
    #region GUNS
    [Header("GUNS")]
    [SerializeField] private List<AudioClip> gunSounds;
    [SerializeField] private AudioClip _grenadeSound;
    [SerializeField] private AudioClip _reloadSound;
    
    public void PlayShotSound(GunType type) => _audioSource.PlayOneShot(gunSounds[(int)type]);
    public void PlayRayGunSound() => _audioSource.PlayOneShot(gunSounds[3]);
    public void PlayGrenadeSound() => _audioSource.PlayOneShot(_grenadeSound);
    public void StopRayGunSound() => _audioSource.Stop();
    public void PlayReloadSound() => _audioSource.PlayOneShot(_reloadSound);
    #endregion


    #region GAME_OVER
    [Header("GAME OVER")]
    [SerializeField] private AudioClip _victorySound;
    [SerializeField] private AudioClip _defeatSound;
    // [SerializeField] private TMPro.TextMeshProUGUI _gameOverMessage;

    private void GameOverSubscription() => EventsManager.Instance.OnGameOver += OnGameOverListener;
    private void OnGameOverListener(bool isVictory)
    {
        _audioSource.PlayOneShot(isVictory ? _victorySound : _defeatSound);
    }

    #endregion

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        // play background music on looop
        _audioSource.clip = _backgroundMusic;
        _audioSource.loop = true;
        _audioSource.Play();
        
        GameOverSubscription();
    }
}