using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private Button menuButton;
    void Start()
    {
        menuButton.onClick.AddListener(MainMenu);
        PlayerPrefs.GetInt("final_score");
    }

    public void MainMenu()
    {
        Debug.Log("MAIN-MENU");
        SceneManager.LoadScene("MainMenu");
    }
}