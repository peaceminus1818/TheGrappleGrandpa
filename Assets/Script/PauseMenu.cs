using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    [SerializeField] GameObject optionsMenu;

    AudioManager audioManager;

    private void Start()
    {
        GameObject audioObject = GameObject.FindGameObjectWithTag("Audio");
        if (audioObject != null)
        {
            audioManager = audioObject.GetComponent<AudioManager>();
        }

    }

    public void Pause()
    {
        if (audioManager != null) audioManager.PlaySFX(audioManager.pause);
        pauseMenu.SetActive(true);
        optionsMenu.SetActive(false);
        Time.timeScale = 0;
    }

    public void Home()
    {
        SceneManager.LoadScene("Main Menu");
        Time.timeScale = 1;
    }

    public void Resume()
    {
        if (audioManager != null) audioManager.PlaySFX(audioManager.unpause);
        pauseMenu.SetActive(false);
        Time.timeScale = 1;
    }

    public void Restart()
    {
        if (audioManager != null) audioManager.PlaySFX(audioManager.unpause);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }

    public void Options()
    {
        optionsMenu.SetActive(true);
        pauseMenu.SetActive(false);
        Time.timeScale = 0;
    }

    public void Cancel()
    {
        optionsMenu.SetActive(false);
        pauseMenu.SetActive(true);
        Time.timeScale = 0;
    }
}
