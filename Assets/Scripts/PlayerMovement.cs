using System.Collections;  
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    InputManager inputManager;
    Vector3 moveDirection;
    Transform cameraObject;
    Rigidbody playerRigidbody;
    public float movementSpeed = 7;
    public float rotationSpeed = 15;

    private void Awake()
    {
        inputManager = GetComponent<InputManager>();
        playerRigidbody = GetComponent<Rigidbody>();
        // Activar interpolación para suavizar visualmente entre pasos de física
        playerRigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        cameraObject = Camera.main.transform;
    }

    public void HandleMovement()
    {
        moveDirection = cameraObject.forward * inputManager.movementInput.y;
        moveDirection += cameraObject.right * inputManager.movementInput.x;
        moveDirection.y = 0;
        moveDirection.Normalize();
        moveDirection = moveDirection * movementSpeed;

        // Usar velocity (no existe linearVelocity)
        playerRigidbody.linearVelocity = moveDirection;
    }

    public void HandleRotation()
    {
        Vector3 targetDirection = Vector3.zero;
        targetDirection = cameraObject.forward * inputManager.movementInput.y;
        targetDirection += cameraObject.right * inputManager.movementInput.x;
        targetDirection.y = 0;

        if (targetDirection.sqrMagnitude > 0.0001f)
        {
            targetDirection.Normalize();
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            // Estas funciones se ejecutan en FixedUpdate desde PlayerManager, usar fixedDeltaTime
            Quaternion playerRotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
            transform.rotation = playerRotation;
        }
    }

    public void HandleAllMovement()
    {
        HandleMovement();
        HandleRotation();
    }
}
