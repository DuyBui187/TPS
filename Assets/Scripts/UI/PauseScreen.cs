using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseScreen : MonoBehaviour
{
    [Header(" Settings ")]
    [SerializeField] private string mainMenuScene;

    public void Resume()
    {
        GameManager.Instance.TogglePause();
        AudioManager.Instance.PlaySound(10);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(mainMenuScene);

        Time.timeScale = 1;
    }
}
