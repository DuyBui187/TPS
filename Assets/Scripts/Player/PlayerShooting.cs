using System.Collections.Generic;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    #region === Serialized Fields ===

    [Header("Gun Settings")]
    [SerializeField] private int currentGun;
    [SerializeField] private List<Gun> allGuns;
    [SerializeField] private List<Gun> unlockableGuns;

    [Header("References")]
    [SerializeField] private Transform firePoint;

    #endregion

    #region === Private Fields ===

    private Gun activeGun;
    private Transform camTrans;
    private PlayerControl playerControl;

    #endregion

    #region === Unity Methods ===

    private void Start()
    {
        camTrans = Camera.main.transform;
        playerControl = PlayerControl.Instance;

        if (allGuns.Count > 0 && allGuns[currentGun] != null)
            EquipGun(allGuns[currentGun]);
        else
            Debug.LogWarning("[PlayerShooting] No valid gun found at start.");
    }

    private void Update()
    {
        if (UIManager.Instance.pauseScreen.activeInHierarchy || GameManager.Instance.levelEnding)
            return;

        HandleShooting();

        if (Input.GetKeyDown(KeyCode.Tab))
            SwitchGun();
    }

    #endregion

    #region === Gun Handling ===

    public void EquipGun(Gun newGun)
    {
        if (newGun == null)
        {
            Debug.LogError("[PlayerShooting] Tried to equip a null gun.");
            return;
        }

        if (!allGuns.Contains(newGun))
        {
            if (unlockableGuns.Contains(newGun))
            {
                allGuns.Add(newGun);
                Debug.Log($"[PlayerShooting] Gun '{newGun.gunName}' unlocked and added to allGuns.");
            }
            else
            {
                Debug.LogWarning($"[PlayerShooting] Tried to equip a gun not in unlockableGuns: {newGun.name}");
                return;
            }
        }

        if (activeGun != null)
            activeGun.gameObject.SetActive(false);

        activeGun = newGun;
        activeGun.gameObject.SetActive(true);

        if (activeGun.firePoint != null)
            firePoint.position = activeGun.firePoint.position;
        else
            Debug.LogWarning($"[PlayerShooting] Gun '{activeGun.gunName}' missing firePoint.");

        UpdateAmmoUI();
    }

    private void SwitchGun()
    {
        if (activeGun != null)
            activeGun.gameObject.SetActive(false);

        currentGun = (currentGun + 1) % allGuns.Count;
        EquipGun(allGuns[currentGun]);
    }

    public Gun GetActiveGun() => activeGun;

    public void AddAmmoToActiveGun(int amount)
    {
        if (activeGun != null)
        {
            activeGun.currentAmmo += amount;
            UpdateAmmoUI();
        }
    }

    public void AddAmmoFromPickup()
    {
        if (activeGun == null) return;

        AddAmmoToActiveGun(activeGun.pickupAmmo);
    }


    #endregion

    #region === Shooting ===

    private void HandleShooting()
    {
        if (playerControl == null || !Input.GetMouseButton(1))
            return;

        if (!playerControl.GetComponent<CharacterController>().isGrounded)
            return;

        if (Input.GetMouseButtonDown(0) && activeGun.fireCounter <= 0)
        {
            AimAtTarget();
            FireShot();
        }

        if (Input.GetMouseButton(0) && activeGun.canAutoFire && activeGun.fireCounter <= 0)
            FireShot();
    }

    private void AimAtTarget()
    {
        if (Physics.Raycast(camTrans.position, camTrans.forward, out RaycastHit hit, 50f))
        {
            if (Vector3.Distance(camTrans.position, hit.point) > 2f)
                firePoint.LookAt(hit.point);
        }
        else firePoint.LookAt(camTrans.position + camTrans.forward * 30f);
    }

    private void FireShot()
    {
        if (activeGun.currentAmmo <= 0)
            return;

        activeGun.currentAmmo--;

        GameObject bulletObj = Instantiate(activeGun.bullet, firePoint.position, Quaternion.identity);

        Bullet bullet = bulletObj.GetComponent<Bullet>();

        if (bullet != null)
        {
            Vector3 shootDirection;

            if (Physics.Raycast(camTrans.position, camTrans.forward, out RaycastHit hit, 50f))
                shootDirection = (hit.point - firePoint.position).normalized;
            else
                shootDirection = camTrans.forward;

            bullet.SetDirection(shootDirection);
        }

        activeGun.fireCounter = activeGun.fireRate;
        UpdateAmmoUI();
    }

    #endregion

    #region === UI ===

    private void UpdateAmmoUI()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.ammoText.text = $"AMMO: {activeGun.currentAmmo}";
    }

    #endregion
}
