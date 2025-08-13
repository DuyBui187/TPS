// ===== Gun.cs =====
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    #region === Serialized Fields ===

    [Header("References")]
    public Transform firePoint;

    [Header("Settings")]
    public GameObject bullet;
    public bool canAutoFire = false;
    public float fireRate = 0.3f;
    public int currentAmmo = 10;
    public int pickupAmmo = 5;
    public string gunName = "Pistol";

    #endregion

    #region === Runtime Fields ===

    [HideInInspector]
    public float fireCounter;

    #endregion

    #region === Unity Callbacks ===

    private void Update()
    {
        if (fireCounter > 0f)
            fireCounter -= Time.deltaTime;
    }

    #endregion

    #region === Public Methods ===

    public void GetAmmo()
    {
        currentAmmo += pickupAmmo;
        UIManager.Instance.ammoText.text = $"AMMO: {currentAmmo}";
    }

    #endregion
}
