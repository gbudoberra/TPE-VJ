using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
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
            // StartCoroutine(loadAsyncScene("VictoryScene"));
        }
        else
        {
            SceneManager.LoadScene("DefeatScene");
        }
    }

    // IEnumerator loadAsyncScene(string scene){
    //     AsyncOperation load = SceneManager.LoadScene(scene);
    //     while (!load.isDone){
    //         yield return null;
    //     }
    // }

    #endregion

    void Start()
    {
        // _gameOverMessage.text = string.Empty;
        GameOverSubscription();
    }

}