using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject mainMenuPanel;

    public void Play()
    {
        StartCoroutine(LoadGameSceneAsync());
    }

    private IEnumerator LoadGameSceneAsync()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("GAME");
        asyncLoad.allowSceneActivation = true;

        // Optional: show a loading screen here while waiting
        while (!asyncLoad.isDone)
        {
            // You can use asyncLoad.progress to update a loading bar
            yield return null; // Important: yield so the frame continues
        }
    }


    public void Settings()
    {
        Debug.Log("Settings button clicked");
    }

    public void Exit()
    {
#if UNITY_EDITOR
        // For testing in the editor
        Debug.Log("Game would exit now (Editor mode)");
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_ANDROID
        // For Oculus Quest 2 (APK build)
        Debug.Log("Exiting game on Quest 2...");
        Application.Quit();
#else
        // For other platforms
        Application.Quit();
#endif
    }
}
