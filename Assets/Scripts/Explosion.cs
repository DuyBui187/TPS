using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    #region === Serialized Fields ===

    [Header("Settings")]
    [SerializeField] private int damage = 25;
    [SerializeField] private bool damageEnemy = true;
    [SerializeField] private bool damagePlayer = false;

    #endregion

    #region === Unity Callbacks ===

    private void OnTriggerEnter(Collider other)
    {
        if (damageEnemy && other.CompareTag("Enemy"))
        {
            EnemyHealthController enemyHealth = other.GetComponent<EnemyHealthController>();

            if (enemyHealth != null)
                enemyHealth.DamageEnemy(damage);
        }

        if (damagePlayer && other.CompareTag("Player"))
        {
            if (PlayerControl.Instance != null)
                PlayerControl.Instance.stats.DamagePlayer(damage);
        }
    }

    #endregion
}
