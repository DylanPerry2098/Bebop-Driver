using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    public GameObject howToPlayPanel;
    public GameObject settingsPanel;
    public GameObject creditsPanel;
    public string firstLevel;

    public Slider volumeSlider;
    public TMP_Text volumePercentage;

    private void Start()
    {
        CloseHowToPlay();
        CloseSettings();
        CloseCredits();

        float volume = PlayerPrefs.GetFloat("MasterVolume", 0.8f);

        volumeSlider.SetValueWithoutNotify(volume);
        SetVolume(volume);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(firstLevel);
    }

    public void OpenHowToPlay()
    {
        howToPlayPanel.SetActive(true);
    }

    public void CloseHowToPlay()
    {
        howToPlayPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void OpenCredits()
    {
        creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        creditsPanel.SetActive(false);
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;

        volumePercentage.text =
            Mathf.RoundToInt(volume * 100) + "%";

        PlayerPrefs.SetFloat("MasterVolume", volume);
        PlayerPrefs.Save();
    }
}