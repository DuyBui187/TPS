using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : SingletonMonobehaviour<GameManager>
{
    #region === Serialized Fields ===

    [Header("Settings")]
    [SerializeField] private float waitAfterDying = 2f;

    #endregion

    #region === Public Fields ===

    [HideInInspector] public bool levelEnding;

    #endregion

    #region === Unity Callbacks ===

    private void Start()
    {
        AudioManager.Instance.PlayMusic(1);

        LockCursor();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
    }

    #endregion

    #region === Public Methods ===

    public void PlayerDied()
    {
        StartCoroutine(PlayerDiedCoroutine());
    }

    public void TogglePause()
    {
        bool isPaused = UIManager.Instance.pauseScreen.activeInHierarchy;

        if (isPaused && UIManager.Instance.settingsPanel.activeInHierarchy)
        {
            UIManager.Instance.CloseSettings();
            return;
        }

        UIManager.Instance.pauseScreen.SetActive(!isPaused);
        Cursor.lockState = isPaused ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !isPaused;
        Time.timeScale = isPaused ? 1f : 0f;
    }


    #endregion

    #region === Private Methods ===

    private IEnumerator PlayerDiedCoroutine()
    {
        yield return new WaitForSeconds(waitAfterDying);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    #endregion
}
