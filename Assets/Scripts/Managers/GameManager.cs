using System.Collections;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private int _characterLife = 100;
    [SerializeField] private int _maxCharacterLife = 100;
    [SerializeField] private Slider _characterLifeSlider;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private ZombieMovementManager _zombiePrefab;
    [SerializeField] private Transform _zombieSpawn;
    [SerializeField] private TextMeshProUGUI _infoMessage;
    [SerializeField] private int _zombiesLeft;
    [SerializeField] private int _zombiesFromWave;
    private FactorySpawner<ZombieMovementManager> _zombieSpawner = new FactorySpawner<ZombieMovementManager>();

    #region SINGLETON

    static public GameManager Instance;

    private void Awake()
    {
        if (Instance != null) Destroy(Instance);
        Instance = this;
    }
    #endregion

    #region GAME_OVER
    [SerializeField] private bool _isGameOver = false;
    [SerializeField] private bool _isVictory = false;
    [SerializeField] private Text _gameOverMessage;

    private void GameOverSubscription() => EventsManager.Instance.OnGameOver += OnGameOverListener;
    private void OnGameOverListener(bool isVictory)
    {
        _isGameOver = true;
        _isVictory = isVictory;
        if (_isVictory)
        {
            SceneManager.LoadScene("VictoryScene");
        }
        else
        {
            Debug.Log("GAME OVER LOADING");
            PlayerPrefs.SetInt("final_score", _score);
            // StartCoroutine(LoadSceneAsync("GameOverScene"));
            SceneManager.LoadScene("GameOverScene");
        }
    }

    IEnumerator LoadSceneAsync(string scene)
    {
        AsyncOperation operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(scene);
        float progress = Mathf.Clamp01(operation.progress / 0.9f);
        while (!operation.isDone)
        {
            if(progress >= 0.99f)
                operation.allowSceneActivation = true;
        }

        yield return null;
    }

    #endregion

    #region SCORE
    [SerializeField] private int _score;
    public int Score() => _score;
    private void ScoreUpdateSubscription() => EventsManager.Instance.OnScoreUpdate += OnScoreUpdateListener;
    private void OnScoreUpdateListener(int score)
    {
        _score += score;
        _scoreText.text = _score.ToString();
    }

    private void CharacterLifeUpdateSubscription() => EventsManager.Instance.OnPlayerLifeUpdate += OnPlayerLifeListener;
    private void OnPlayerLifeListener(int life)
    {
        Debug.Log("LIFE UPDATED: " + life);
        _characterLife = life;
        _characterLifeSlider.value = _characterLife/((float)_maxCharacterLife);
        Debug.Log("LIFE SLIDER VALUE: " + _characterLifeSlider.value);
    }

    private void MagSizeUpdateSubscription() => EventsManager.Instance.OnUpdateMagSize += OnMagSizeUpdateListener;
    private void OnMagSizeUpdateListener(int magSize)
    {
        _infoMessage.text = "Mag Size Upgraded!";
        _infoMessage.enabled = true;
        StartCoroutine(ClearInfoMessage());
    }
    private void DamageUpdateSubscription() => EventsManager.Instance.OnUpdateBulletDamage += OnDamageUpdateListener;
    private void OnDamageUpdateListener(float damage)
    {
        _infoMessage.text = "Damage Upgraded!";
        _infoMessage.enabled = true;
        StartCoroutine(ClearInfoMessage());
    }
    private void LifeSizeUpdateSubscription() => EventsManager.Instance.OnPlayerLifeSizeUpdate += OnLifeSizeUpdateListener;
    private void OnLifeSizeUpdateListener(int lifeSize)
    {
        _infoMessage.text = "Life Size Upgraded!";
        _infoMessage.enabled = true;
        _maxCharacterLife += lifeSize;
        StartCoroutine(ClearInfoMessage());
    }

    private void OnLifeHealedSubscription() => EventsManager.Instance.OnHealed += OnLifeHealedListener;
    private void OnLifeHealedListener(int life)
    {
        _infoMessage.text = "Healed " + life + " HP!";
        _infoMessage.enabled = true;
        StartCoroutine(ClearInfoMessage());
    }

    private void ZombieWaveStartedSubscription() => EventsManager.Instance.OnZombieWaveStarted += OnZombieWaveStartedListener;
    private void OnZombieWaveStartedListener(int waveNumber, int zombiesLeft)
    {
        Debug.Log("Zombies left: " + _zombiesLeft);
        Debug.Log("Progress slider value: " + _progressSlider.value);
        _progressSlider.value = 1f;
        _zombiesLeft = zombiesLeft;
        _zombiesFromWave = zombiesLeft;
        _infoMessage.text = "Starting wave " + waveNumber ;
        _infoMessage.enabled = true;
        StartCoroutine(ClearInfoMessage());
    }

    private void ZombieKilledSubscription() => EventsManager.Instance.OnEnemyKilled += OnZombieKilledListener;
    private void OnZombieKilledListener()
    {
        _zombiesLeft--;
        _progressSlider.value = _zombiesLeft / (float)_zombiesFromWave;
        Debug.Log("Zombies left: " + _zombiesLeft);
        Debug.Log("Progress slider value: " + _progressSlider.value);
    }


    // coroutine to clear info message after 2 seconds
    private IEnumerator ClearInfoMessage()
    {
        yield return new WaitForSeconds(2);
        _infoMessage.text = string.Empty;
        _infoMessage.enabled = false;
    }
    #endregion

    void Start()
    {
        // _gameOverMessage.text = string.Empty;
        _scoreText.text = "0";
        GameOverSubscription();
        ScoreUpdateSubscription();
        CharacterLifeUpdateSubscription();
        MagSizeUpdateSubscription();
        DamageUpdateSubscription();
        LifeSizeUpdateSubscription();
        OnLifeHealedSubscription();
        ZombieWaveStartedSubscription();
        ZombieKilledSubscription();
    }

}