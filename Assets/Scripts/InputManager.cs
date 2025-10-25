using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    Transform playerTransform;
    Camera camara;
    PlayerController playerControls;
    public Vector2 movementInput;
    Vector3 verticalInput;
    Vector2 horizontalInput;

    private void OnEnable()
    {
        if (playerControls == null)
        {
            playerControls = new PlayerController();

            playerControls.Movements.MovementHorizontal.performed += ctx => movementInput = ctx.ReadValue<Vector2>();
        }
        playerControls.Movements.Enable();
    }
    private void OnDisable()
    {
        playerControls.Movements.Disable();
    }
    private void HandleMovementInput()
    {
        verticalInput = new Vector3(0, movementInput.y, 0);
        horizontalInput = new Vector2(movementInput.x, 0);
    }
    public void HandleAllInputs()
    {
        HandleMovementInput();
    }

    // Método para asignar el transform del jugador a la cámara (usa CameraFollow en lugar de parentar)
    public void SetCameraFollow(Transform target)
    {
        if (camara == null)
        {
            camara = Camera.main;
        }
        if (camara != null && target != null)
        {
            var follow = camara.GetComponent<CameraFollow>();
            if (follow == null)
            {
                follow = camara.gameObject.AddComponent<CameraFollow>();
            }
            follow.SetTarget(target);
        }
    }
}

