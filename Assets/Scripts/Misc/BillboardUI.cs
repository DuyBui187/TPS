using UnityEngine;

public class BillboardUI : MonoBehaviour
{
    private Transform camTransform;

    private void Start()
    {
        if (Camera.main != null)
            camTransform = Camera.main.transform;
        else
            Debug.LogWarning("[BillboardUI] Main Camera not found!");
    }

    private void LateUpdate()
    {
        if (camTransform == null) return;

        Vector3 direction = camTransform.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = lookRotation;
    }
}
