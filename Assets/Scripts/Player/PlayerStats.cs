using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    #region === Serialized Fields ===

    [Header("Settings")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float invincibleLength = 1f;

    #endregion

    #region === Private Fields ===

    private int currentHealth;
    private float invincCounter;

    #endregion

    #region === Unity Callbacks ===

    private void Start()
    {
        currentHealth = maxHealth;

        UIManager.Instance.healthSlider.maxValue = maxHealth;
        UIManager.Instance.healthSlider.value = currentHealth;
        UIManager.Instance.healthText.text = $"HEALTH: {currentHealth}/{maxHealth}";
    }

    private void Update()
    {
        if (invincCounter > 0f)
            invincCounter -= Time.deltaTime;
    }

    #endregion

    #region === Public Methods ===

    /// <summary>
    /// Damages the player and handles death, invincibility, and UI updates.
    /// </summary>
    public void DamagePlayer(int damageAmount)
    {
        if (invincCounter > 0f || GameManager.Instance.levelEnding)
            return;

        currentHealth = Mathf.Max(currentHealth - damageAmount, 0);

        AudioManager.Instance.PlaySound(7);
        UIManager.Instance.ShowDamage();

        if (currentHealth <= 0)
            HandlePlayerDeath();

        invincCounter = invincibleLength;
        UpdateHealthUI();
    }

    /// <summary>
    /// Heals the player and updates UI.
    /// </summary>
    public void HealPlayer(int healAmount)
    {
        currentHealth = Mathf.Min(currentHealth + healAmount, maxHealth);
        UpdateHealthUI();
    }

    #endregion

    #region === Private Methods ===

    /// <summary>
    /// Updates the health bar and text UI.
    /// </summary>
    private void UpdateHealthUI()
    {
        UIManager.Instance.healthSlider.value = currentHealth;
        UIManager.Instance.healthText.text = $"HEALTH: {currentHealth}/{maxHealth}";
    }

    /// <summary>
    /// Handles player death logic and related effects.
    /// </summary>
    private void HandlePlayerDeath()
    {
        gameObject.SetActive(false);

        GameManager.Instance.PlayerDied();

        AudioManager.Instance.StopMusics();
        AudioManager.Instance.PlaySound(6);
        AudioManager.Instance.StopSound(7);
    }

    #endregion
}
