using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimation : MonoBehaviour
{
    [Header("Animator Layer Settings")]
    [SerializeField] private int pistolAimLayer = 1;
    [SerializeField] private int otherAimLayer = 2;

    private Animator animator;
    private PlayerShooting playerShooting;
    private PlayerControl playerControl;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        playerControl = PlayerControl.Instance;
        if (playerControl != null)
            playerShooting = playerControl.shooting;
    }

    private void Update()
    {
        HandleAiming();
    }

    private void HandleAiming()
    {
        if (playerShooting == null || playerShooting.GetActiveGun() == null || playerControl == null)
        {
            ResetAiming();
            return;
        }

        // Ngăn ngắm khi đang nhảy
        if (!playerControl.GetComponent<CharacterController>().isGrounded)
        {
            ResetAiming();
            return;
        }

        Gun currentGun = playerShooting.GetActiveGun();
        bool isAiming = Input.GetMouseButton(1);

        if (!isAiming)
        {
            ResetAiming();
            return;
        }

        bool isPistol = currentGun.gunName.ToLower().Contains("pistol");

        animator.SetLayerWeight(pistolAimLayer, isPistol ? 1f : 0f);
        animator.SetLayerWeight(otherAimLayer, isPistol ? 0f : 1f);
        animator.SetBool("AimPistol", isPistol);
        animator.SetBool("AimOther", !isPistol);
    }

    private void ResetAiming()
    {
        animator.SetLayerWeight(pistolAimLayer, 0f);
        animator.SetLayerWeight(otherAimLayer, 0f);
        animator.SetBool("AimPistol", false);
        animator.SetBool("AimOther", false);
    }
}
