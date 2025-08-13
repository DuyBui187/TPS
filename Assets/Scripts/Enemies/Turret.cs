using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour
{
    #region === Serialized Fields ===

    [Header("Elements")]
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform gun;
    [SerializeField] private Transform firePoint;

    [Header("Settings")]
    [SerializeField] private float rangeToTargetPlayer = 10f;
    [SerializeField] private float timeBetweenShots = 0.5f;
    [SerializeField] private float rotateSpeed = 45f;

    #endregion

    #region === Private Fields ===

    private float shotCounter;

    #endregion

    #region === Unity Callbacks ===

    private void Start()
    {
        shotCounter = timeBetweenShots;
    }

    private void Update()
    {
        HandleTargetingAndShooting();
    }

    #endregion

    #region === Private Methods ===

    private void HandleTargetingAndShooting()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, PlayerControl.Instance.transform.position);

        if (distanceToPlayer < rangeToTargetPlayer)
        {
            AimAtPlayer();
            shotCounter -= Time.deltaTime;

            if (shotCounter <= 0f)
            {
                Shoot();
                shotCounter = timeBetweenShots;
            }
        }

        else
        {
            ResetShotCounter();
            IdleRotation();
        }
    }

    private void AimAtPlayer()
    {
        Vector3 targetPosition = PlayerControl.Instance.transform.position + new Vector3(0f, 0.6f, 0f);
        gun.LookAt(targetPosition);
    }

    private void Shoot()
    {
        Instantiate(bullet, firePoint.position, firePoint.rotation);
    }

    private void ResetShotCounter()
    {
        shotCounter = timeBetweenShots;
    }

    private void IdleRotation()
    {
        Quaternion targetRotation = Quaternion.Euler(0f, gun.eulerAngles.y + 10f, 0f);
        gun.rotation = Quaternion.Lerp(gun.rotation, targetRotation, rotateSpeed * Time.deltaTime);
    }

    #endregion
}
