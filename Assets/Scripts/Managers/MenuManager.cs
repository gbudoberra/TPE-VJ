using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private TMP_InputField nameInputField;
    void Start()
    {
        
        playButton.onClick.AddListener(PlayGame);
    }

    public void PlayGame()
    {
        String newName = nameInputField.text;
        if(string.IsNullOrEmpty(newName))
        {
            newName = "Player";
        }
        Debug.Log("Player Name: " + newName);
        PlayerPrefs.SetString("playerName", newName);
        Debug.Log("PLAYING GAME");
        SceneManager.LoadScene("Preloader");
    }
}