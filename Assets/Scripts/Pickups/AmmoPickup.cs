using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerShooting shooting = PlayerControl.Instance.shooting;

            if (shooting != null)
            {
                shooting.AddAmmoFromPickup();
                AudioManager.Instance.PlaySound(3);
                Destroy(gameObject);
            }
        }
    }
}
