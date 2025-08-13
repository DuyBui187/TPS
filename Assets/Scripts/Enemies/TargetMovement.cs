using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetMovement : MonoBehaviour
{
    [Header(" Settings ")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float rotateSpeed;
    [SerializeField] private bool shouldMove;
    [SerializeField] private bool shouldRotate;

    void Update()
    {
        if (shouldMove)
            transform.position += new Vector3(moveSpeed, 0f, 0f) * Time.deltaTime;

        if (shouldRotate)
            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles +
                new Vector3(0f, rotateSpeed * Time.deltaTime, 0f));
    }
}
