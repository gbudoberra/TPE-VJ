using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AsyncLoader : MonoBehaviour
{

    [SerializeField] private Slider _progressBar;
    [SerializeField] private TextMeshProUGUI _progressText;

    void Start()
    {
        StartCoroutine(LoadSceneAsync());
    }

    IEnumerator LoadSceneAsync()
    {
        AsyncOperation operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("GameScene");
        operation.allowSceneActivation = false;
        
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            _progressBar.value = progress;
            _progressText.text = (progress * 100f).ToString("F2") + "%";
            if(progress >= 0.9f)
            {
                _progressText.text = "Press Space to continue...";
                Debug.Log("LOADING");
                if (Input.GetKey(KeyCode.Space))
                {
                    Debug.Log("SPACE PRESSED");
                    operation.allowSceneActivation = true;
                }
            }

            yield return null;
        }
    }
}
