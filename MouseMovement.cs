using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    float xRotation = 0f;
    float yRotation = 0f;
    float Mousesensitivity = 500f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * Mousesensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * Mousesensitivity * Time.deltaTime;
        // roatate the player body, around x axis, move mouse up body goes down
        xRotation -= mouseY;
        // clamp the x rotation to prevent flipping
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        // look left and right
        yRotation += mouseX;

        // apply rotations to transfrom
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);

    }
}