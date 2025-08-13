using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LoadingManager : SingletonMonobehaviour<LoadingManager>
{
    #region === UI References ===

    [Header("UI")]
    [SerializeField] private Slider loadingBar;
    [SerializeField] private TextMeshProUGUI progressText;

    #endregion

    #region === Settings ===

    [Header("Settings")]
    [SerializeField] private float initialDelay = 0.5f;
    [SerializeField] private string defaultSceneName = "Level1";

    private string targetScene;

    #endregion

    #region === Unity Events ===

    private void Start()
    {
        targetScene = PlayerPrefs.GetString("CurrentLevel", string.Empty);

        if (progressText != null)
        {
            progressText.outlineWidth = 0.4f;
            progressText.outlineColor = Color.grey;
        }

        StartCoroutine(AutoLoadScene());

        AudioManager.Instance.StopMusics();
    }

    #endregion

    #region === Scene Loading Logic ===

    private IEnumerator AutoLoadScene()
    {
        yield return new WaitForSeconds(initialDelay);
        LoadScene(targetScene);
    }

    public void LoadScene(string sceneToLoad)
    {
        StartCoroutine(LoadLevelAsync(sceneToLoad));
    }

    private IEnumerator LoadLevelAsync(string sceneToLoad)
    {
        float duration = 5f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / duration);
            if (loadingBar) loadingBar.value = progress;
            if (progressText) progressText.text = "Loading..." + (progress * 100f).ToString("F0") + "%";
            yield return null;
        }

        if (loadingBar) loadingBar.value = 1f;
        if (progressText) progressText.text = "Loading...100%";

        yield return null;

        string candidate = !string.IsNullOrEmpty(sceneToLoad) ? sceneToLoad : defaultSceneName;

        if (!string.IsNullOrEmpty(candidate) && Application.CanStreamedLevelBeLoaded(candidate))
            SceneManager.LoadScene(candidate);
    }

    #endregion
}
