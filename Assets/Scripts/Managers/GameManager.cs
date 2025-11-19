using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private int _characterLife;
    [SerializeField] private Slider _characterLifeSlider;
    [SerializeField] private ZombieMovementManager _zombiePrefab;
    [SerializeField] private Transform _zombieSpawn;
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
        if(_score%100 == 0)
        {
            Debug.Log("SPAWNING ZOMBIE");
            _zombieSpawner.Fabricate(_zombiePrefab, _zombieSpawn,  _zombieSpawn);
        }
        // Debug.Log("SCORE: " + _score);
    }

    private void CharacterLifeUpdateSubscription() => EventsManager.Instance.OnPlayerLifeUpdate += OnPlayerLifeListener;
    private void OnPlayerLifeListener(int life)
    {
        // Debug.Log("LIFE UPDATED: " + life);
        _characterLife = life;
        _characterLifeSlider.value = _characterLife/100f;
    }
    #endregion

    void Start()
    {
        // _gameOverMessage.text = string.Empty;
        _scoreText.text = "0";
        GameOverSubscription();
        ScoreUpdateSubscription();
        CharacterLifeUpdateSubscription();
    }

}