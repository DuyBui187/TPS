using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class AimController : MonoBehaviour
{
    [Header(" Elements ")]
    [SerializeField] private Rig rigObject;

    private bool on;
    private PlayerShooting playerShooting;

    void Start()
    {
        rigObject.weight = 0.0f;
        playerShooting = PlayerControl.Instance.shooting;
    }

    void Update()
    {
        Vector3 pos = Input.mousePosition;
        pos.z = 3000;
        Vector3 wPos = Camera.main.ScreenToWorldPoint(pos);

        if (Input.GetMouseButtonDown(1))
        {
            // Chỉ bật rig nếu súng không phải là pistol
            if (playerShooting != null && playerShooting.GetActiveGun() != null &&
                !playerShooting.GetActiveGun().gunName.Equals("Pistol"))
            {
                on = true;
                rigObject.weight = 1.0f;
            }
        }

        if (Input.GetMouseButtonUp(1))
        {
            on = false;
            rigObject.weight = 0.0f;
        }

        if (on)
            transform.LookAt(wPos);
    }
}
