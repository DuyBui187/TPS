using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Elements")]
    [SerializeField] private Rigidbody rig;
    [SerializeField] private GameObject impactEffect;

    [Header("Settings")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private int damage = 1;
    [SerializeField] private bool damageEnemy = true;
    [SerializeField] private bool damagePlayer = false;

    private Vector3 shootDirection;

    // Gọi từ PlayerShooting để set hướng chính xác
    public void SetDirection(Vector3 direction)
    {
        shootDirection = direction.normalized;
    }

    private void Start()
    {
        if (shootDirection == Vector3.zero)
            shootDirection = transform.forward;

        transform.rotation = Quaternion.LookRotation(shootDirection);
        rig.velocity = shootDirection * moveSpeed;
    }

    private void Update()
    {
        CountdownLife();
    }

    private void OnTriggerEnter(Collider other)
    {
        HandleCollision(other);
    }

    private void CountdownLife()
    {
        lifeTime -= Time.deltaTime;
        if (lifeTime <= 0f)
            Destroy(gameObject);
    }

    private void HandleCollision(Collider other)
    {
        if (other.CompareTag("Enemy") && damageEnemy)
            other.GetComponent<EnemyHealthController>()?.DamageEnemy(damage);

        if (other.CompareTag("Headshot") && damageEnemy)
            other.transform.parent.GetComponent<EnemyHealthController>()?.DamageEnemy(damage * 2);

        if (other.CompareTag("Player") && damagePlayer)
            PlayerControl.Instance?.stats.DamagePlayer(damage);

        SpawnImpactEffect();
        Destroy(gameObject);
    }

    private void SpawnImpactEffect()
    {
        Vector3 spawnPos = transform.position - shootDirection * moveSpeed * Time.deltaTime;
        Instantiate(impactEffect, spawnPos, transform.rotation);
    }
}
