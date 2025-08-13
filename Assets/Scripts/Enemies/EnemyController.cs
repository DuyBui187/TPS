using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    #region === Serialized Fields ===

    [Header("References")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Animator anim;

    [Header("Chase Settings")]
    [SerializeField] private float distanceToChase = 10f;
    [SerializeField] private float distanceToLose = 15f;
    [SerializeField] private float distanceToStop = 2f;
    [SerializeField] private float keepChasingTime = 5f;

    [Header("Combat Settings")]
    [SerializeField] private float fireRate = 0.3f;
    [SerializeField] private float waitBetweenShot = 2f;
    [SerializeField] private float timeToShoot = 1f;

    #endregion

    #region === Private Fields ===

    private Vector3 startPoint;
    private Vector3 targetPoint;

    private float fireCount;
    private float shotWaitCounter;
    private float shootTimeCounter;
    private float chaseCounter;

    private bool chasing;
    private bool wasShot;

    private float smoothedSpeed;
    private float speedVelocity;

    private bool isFiring; // Dùng để chặn gọi coroutine liên tục

    #endregion

    #region === Unity Callbacks ===

    private void Start()
    {
        startPoint = transform.position;
        ResetShootingTimers();
        agent.isStopped = true;
        anim.SetFloat("moveSpeed", 0f);
    }

    private void Update()
    {
        if (!PlayerControl.Instance) return;

        targetPoint = PlayerControl.Instance.transform.position;
        targetPoint.y = transform.position.y;

        if (chasing)
            HandleChaseState();
        else
            HandleIdleState();

        UpdateAnimator();
    }

    #endregion

    #region === Public Methods ===

    public void GetShot()
    {
        wasShot = true;
        chasing = true;
        chaseCounter = keepChasingTime;
    }

    #endregion

    #region === Private Methods ===

    private void HandleIdleState()
    {
        float distance = Vector3.Distance(transform.position, targetPoint);

        if (distance <= distanceToChase)
        {
            chasing = true;
            ResetShootingTimers();
            return;
        }

        if (chaseCounter > 0f)
        {
            chaseCounter -= Time.deltaTime;
            if (chaseCounter <= 0f)
                agent.SetDestination(startPoint);
        }

        StopAgent();
    }

    private void HandleChaseState()
    {
        float distance = Vector3.Distance(transform.position, targetPoint);

        if (distance > distanceToLose && !wasShot)
        {
            chasing = false;
            chaseCounter = keepChasingTime;
            StopAgent();
            return;
        }

        wasShot = false;

        if (distance > distanceToStop)
        {
            agent.isStopped = false;
            agent.SetDestination(targetPoint);
            SmoothRotateTowards(targetPoint);
        }
        else
        {
            StopAgent();
            HandleShootingLogic();
        }
    }

    private void HandleShootingLogic()
    {
        if (!PlayerControl.Instance.gameObject.activeInHierarchy)
            return;

        if (shotWaitCounter > 0f)
        {
            shotWaitCounter -= Time.deltaTime;

            if (shotWaitCounter <= 0f)
                shootTimeCounter = timeToShoot;

            return;
        }

        shootTimeCounter -= Time.deltaTime;

        if (shootTimeCounter > 0f)
        {
            fireCount -= Time.deltaTime;

            Vector3 toPlayer = PlayerControl.Instance.transform.position - transform.position;
            toPlayer.y = 0f;

            SmoothRotateTowards(PlayerControl.Instance.transform.position);

            float angle = Vector3.Angle(transform.forward, toPlayer);

            if (fireCount <= 0f && angle <= 5f && !isFiring)
            {
                fireCount = fireRate;
                anim.SetTrigger("fireShot");
                StartCoroutine(DelayedFire());
            }
        }

        else shotWaitCounter = waitBetweenShot;
    }

    private IEnumerator DelayedFire()
    {
        isFiring = true;

        yield return new WaitForSeconds(fireRate);

        if (PlayerControl.Instance != null && PlayerControl.Instance.gameObject.activeInHierarchy)
        {
            firePoint.LookAt(PlayerControl.Instance.transform.position);
            Instantiate(bullet, firePoint.position, firePoint.rotation);
        }

        isFiring = false;
    }

    private void ResetShootingTimers()
    {
        fireCount = 0f;
        shootTimeCounter = timeToShoot;
        shotWaitCounter = waitBetweenShot;
        isFiring = false;
    }

    private void StopAgent()
    {
        if (!agent.isStopped)
        {
            agent.isStopped = true;
            agent.ResetPath();
            agent.velocity = Vector3.zero;
        }
    }

    private void UpdateAnimator()
    {
        float targetSpeed = agent.velocity.magnitude;
        smoothedSpeed = Mathf.SmoothDamp(smoothedSpeed, targetSpeed, ref speedVelocity, 0.1f);
        anim.SetFloat("moveSpeed", smoothedSpeed);
    }

    private void SmoothRotateTowards(Vector3 target)
    {
        Vector3 direction = (target - transform.position).normalized;
        direction.y = 0f;

        if (direction.magnitude > 0.01f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, 6f * Time.deltaTime);
        }
    }

    #endregion
}
