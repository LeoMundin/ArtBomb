using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLocomotion : MonoBehaviour
{

    private PlayerInput input;
    private Vector2 movementInput;
    [SerializedField] Transform followTarget;

 
    void Update()
    {
        // move the camera target around the scene
        OnMove();
    }

    void OnMove()
    {
        transform.Translate(Vector3.up * movementInput.y);
        transform.Translate(Vector3.right * movementInput.x);
    }

    private void OnEnable()
    {
        input.Enable();
        input.Camera.Movement.performed += ctx => movementInput = ctx.ReadValue<vector2>();
    }

    private void OnDisable()
    {
        input.Disable();
        input.Camera.Movement.performed -= ctx => movementInput = ctx.ReadValue<vector2>();
    }
}
