using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private Button playButton;
    void Start()
    {
        playButton.onClick.AddListener(PlayGame);
    }

    public void PlayGame()
    {
        Debug.Log("PLAYING GAME");
        SceneManager.LoadScene("GameScene");
    }
}