using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryScreen : MonoBehaviour
{
    #region === Serialized Fields ===

    [Header("UI Elements")]
    [SerializeField] private GameObject textBox;
    [SerializeField] private GameObject returnButton;
    [SerializeField] private Image blackScreen;

    [Header("Settings")]
    [SerializeField] private string completeScene;
    [SerializeField] private float timeBetweenShowing = 1f;
    [SerializeField] private float blackScreenFade = 2f;

    #endregion

    #region === Unity Callbacks ===

    private void Start()
    {
        AudioManager.Instance.PlayMusic(2);

        StartCoroutine(ShowObjectsCoroutine());

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        FadeOutBlackScreen();
    }

    #endregion

    #region === Public Methods ===

    /// <summary>
    /// Loads the scene defined in completeScene.
    /// </summary>
    public void MainMenu()
    {
        SceneManager.LoadScene(completeScene);
    }

    #endregion

    #region === Private Methods ===

    /// <summary>
    /// Fades out the black overlay at the start.
    /// </summary>
    private void FadeOutBlackScreen()
    {
        float newAlpha = Mathf.MoveTowards(blackScreen.color.a, 0f, blackScreenFade * Time.deltaTime);
        blackScreen.color = new Color(blackScreen.color.r, blackScreen.color.g, blackScreen.color.b, newAlpha);
    }

    /// <summary>
    /// Gradually shows UI elements (text, then button).
    /// </summary>
    private IEnumerator ShowObjectsCoroutine()
    {
        yield return new WaitForSeconds(timeBetweenShowing);
        textBox.SetActive(true);

        yield return new WaitForSeconds(timeBetweenShowing);
        returnButton.SetActive(true);
    }

    #endregion
}
