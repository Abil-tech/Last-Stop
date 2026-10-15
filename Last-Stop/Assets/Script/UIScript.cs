using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Android;

public class UIscript : MonoBehaviour
{
    public GameObject Settings;
    public GameObject PauseMenu;
    public Button play;
    public Button Quit;
    public GameObject NamaGame;
    public Button SettingButton;

    [Header("Continue Mode (for returning players)")]
    public string gameSceneName = "lingga-fem"; 
    public Button continueButton;               

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip clickSound;

    void Start()
    {
        bool hasEscaped = PlayerPrefs.GetInt("HasEscaped", 0) == 1;
        if (hasEscaped && continueButton != null)
        {
            continueButton.gameObject.SetActive(true);
        }
    }

    public void PlayClickSound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }

    public void Play()
    {
        PlayClickSound();
        bool hasEscaped = PlayerPrefs.GetInt("HasEscaped", 0) == 1;
        if (hasEscaped)
        {
            SceneManager.LoadScene(gameSceneName);
        }
        else
        {
            SceneManager.LoadScene("cut-scene");
        }
    }

    public void QuitFunction()
    {
        PlayClickSound();
        Application.Quit();
    }

    public void Setting()
    {
        PlayClickSound();
        Settings.SetActive(true);
        play.gameObject.SetActive(false);
        Quit.gameObject.SetActive(false);
        SettingButton.gameObject.SetActive(false);
        NamaGame.SetActive(false);
    }

    public void SettingExit()
    {
        PlayClickSound();
        Settings.SetActive(false);
        play.gameObject.SetActive(true);
        Quit.gameObject.SetActive(true);
        SettingButton.gameObject.SetActive(true);
        NamaGame.SetActive(true);
    }

    public void Pause()
    {
        PlayClickSound();
        PauseMenu.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        PlayClickSound();
        PauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void GameExit()
    {
        PlayClickSound();
        SceneManager.LoadScene("Main-Menu");
        Time.timeScale = 1f;
    }
}