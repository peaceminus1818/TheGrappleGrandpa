using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    MenuAudioManager audioManager;

    private void Awake()
    {
        GameObject audioObject = GameObject.FindGameObjectWithTag("Audio");
        if (audioObject != null)
        {
            audioManager = audioObject.GetComponent<MenuAudioManager>();
        }
    }

    public void PlayGame()
    {
        if (audioManager != null)
        {
            audioManager.PlaySFX(audioManager.confirm);
            StartCoroutine(WaitForAudioThenLoadScene(audioManager.confirm.length, "Level"));
        }
        else
        {
            SceneManager.LoadSceneAsync("Level");
        }
    }

    public void QuitGame()
    {
        if (audioManager != null)
        {
            audioManager.PlaySFX(audioManager.cancel);
            StartCoroutine(WaitForAudioThenQuit(audioManager.cancel.length));
        }
        else
        {
            Application.Quit();
        }
    }

    public void HowToPlay()
    {
        if (audioManager != null) audioManager.PlaySFX(audioManager.confirm);
    }

    public void Cancel()
    {
        if (audioManager != null) audioManager.PlaySFX(audioManager.cancel);
    }

    IEnumerator WaitForAudioThenLoadScene(float delay, string sceneName)
    {
        yield return new WaitForSecondsRealtime(delay);
        SceneManager.LoadSceneAsync(sceneName);
    }

    IEnumerator WaitForAudioThenQuit(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        Application.Quit();
    }
}
