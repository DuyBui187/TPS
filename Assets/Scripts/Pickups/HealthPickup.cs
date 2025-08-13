using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    #region === Serialized Fields ===

    [Header("Settings")]
    [SerializeField] private int healAmount = 10;

    #endregion

    #region === Private Fields ===

    private bool collected = false;

    #endregion

    #region === Unity Callbacks ===

    private void OnTriggerEnter(Collider other)
    {
        if (!collected && other.CompareTag("Player"))
        {
            collected = true;

            PlayerControl.Instance.stats.HealPlayer(healAmount);
            AudioManager.Instance.PlaySound(5);

            Destroy(gameObject);
        }
    }

    #endregion
}
