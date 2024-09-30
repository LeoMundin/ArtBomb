using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    private PlayerInput input;
    private Vector2 movementInput;

    [SerializeField] CinemachineFreeLook cam;
    [SerializeField] float moveSpeed = 5f;

    // Start is called before the first frame update
    void Awake()
    {
        input = new PlayerInput();
    }

    // Update is called once per frame
    void Update()
    {
        // Calculates the forwards direction based off of surface normal then creates a new orentation using the LookRotation function
        Vector3 cross = Vector3.Cross(Camera.main.transform.right, transform.up);
        Quaternion surfaceOrientation = Quaternion.LookRotation(cross, transform.up);
        transform.rotation = surfaceOrientation;

        Vector3 moveDir = transform.forward * movementInput.y + transform.right * movementInput.x;
        transform.position += moveDir * moveSpeed * Time.deltaTime;
    }

    private void OnEnable()
    {
        input.Enable();
        input.Camera.Movement.performed += ctx => movementInput = ctx.ReadValue<Vector2>();
    }

    private void OnDisable()
    {
        input.Disable();
        input.Camera.Movement.performed -= ctx => movementInput = ctx.ReadValue<Vector2>();
    }

}
