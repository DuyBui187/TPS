using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Gun gunToEquip;

    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !collected)
        {
            collected = true;

            PlayerControl.Instance.shooting.EquipGun(gunToEquip);
            AudioManager.Instance.PlaySound(4);

            Destroy(gameObject);
        }
    }
}
