using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Button continueButton;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private GameObject quitPanel;

    private void Start()
    {
        AudioManager.Instance.PlayMusic(0);
        continueButton.interactable = PlayerPrefs.HasKey("CurrentLevel");
    }

    public void NewGame()
    {
        PlayerPrefs.DeleteKey("CurrentLevel");
        PlayerPrefs.Save();
        GoToLoadingScreen();
    }

    public void Continue()
    {
        GoToLoadingScreen();
    }

    public void GoToLoadingScreen()
    {
        ClickSound();
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        ClickSound();
        Application.Quit();
    }

    public void OpenSettings() => TogglePanel(settingsPanel, true);
    public void OpenHowToPlay() => TogglePanel(howToPlayPanel, true);
    public void OpenQuitPanel() => TogglePanel(quitPanel, true);
    public void CloseSettings() => TogglePanel(settingsPanel, false);
    public void CloseHowToPlay() => TogglePanel(howToPlayPanel, false);
    public void CloseQuitPanel() => TogglePanel(quitPanel, false);

    private void TogglePanel(GameObject panel, bool active)
    {
        ClickSound();
        panel.SetActive(active);
    }

    private void ClickSound() => AudioManager.Instance.PlaySound(10);
}
