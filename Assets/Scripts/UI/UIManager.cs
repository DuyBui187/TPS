using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Handles UI elements like health, ammo, effects, pause/settings screen.
/// </summary>
public class UIManager : SingletonMonobehaviour<UIManager>
{
    #region === Serialized Fields ===

    [Header("UI Texts")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI ammoText;

    [Header("Sliders")]
    public Slider healthSlider;

    [Header("Panels")]
    public GameObject pauseScreen;
    public GameObject settingsPanel;

    [Header("Effects")]
    [SerializeField] private Image damageEffect;
    [SerializeField] private Image blackScreen;

    [Header("Effect Settings")]
    [SerializeField] private float damageAlpha = 0.25f;
    [SerializeField] private float damageFadeSpeed = 2f;
    [SerializeField] private float fadeSpeed = 1.5f;

    #endregion

    #region === Unity Callbacks ===

    private void Update()
    {
        UpdateDamageEffect();
        UpdateBlackScreenFade();
    }

    #endregion

    #region === Public Methods ===

    /// <summary>
    /// Triggers the red screen flash when player takes damage.
    /// </summary>
    public void ShowDamage()
    {
        SetImageAlpha(damageEffect, damageAlpha);
    }

    public void OpenSettings() => TogglePanel(settingsPanel, true);
    public void CloseSettings() => TogglePanel(settingsPanel, false);

    #endregion

    #region === Private Methods ===

    private void UpdateDamageEffect()
    {
        if (damageEffect.color.a > 0f)
        {
            float newAlpha = Mathf.Lerp(damageEffect.color.a, 0f, damageFadeSpeed * Time.deltaTime);
            SetImageAlpha(damageEffect, newAlpha);
        }
    }

    private void UpdateBlackScreenFade()
    {
        float targetAlpha = GameManager.Instance.levelEnding ? 1f : 0f;
        float newAlpha = Mathf.Lerp(blackScreen.color.a, targetAlpha, fadeSpeed * Time.deltaTime);
        SetImageAlpha(blackScreen, newAlpha);
    }

    private void SetImageAlpha(Image image, float alpha)
    {
        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }

    private void TogglePanel(GameObject panel, bool active)
    {
        ClickSound();
        panel.SetActive(active);
    }

    private void ClickSound()
    {
        AudioManager.Instance.PlaySound(10);
    }

    #endregion
}
