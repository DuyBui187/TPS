using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Slider healthSlider;
    private EnemyController theEC;

    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;

    private void Start()
    {
        theEC = GetComponent<EnemyController>();

        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    public void DamageEnemy(int damageAmount)
    {
        currentHealth -= damageAmount;

        if (theEC != null)
            theEC.GetShot();

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        if (currentHealth <= 0)
        {
            Destroy(gameObject);

            AudioManager.Instance.PlaySound(2);
        }
    }
}
