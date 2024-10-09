using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    private PlayerInput input;
    private Vector2 movementInput;

    private bool hasReset = true;


    [SerializeField] CinemachineFreeLook cam;
    [SerializeField] GameObject playerRef;
    [SerializeField] float moveSpeed = 5f;

    // Start is called before the first frame update
    void Awake()
    {
        input = new PlayerInput();
    }

    private void Start()
    {
        playerRef = PlayerSingleton.Instance.playerObj;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (movementInput != Vector2.zero) 
        {
            // Allows the cammera to move around the scene with WASD or stick controls
            OnMoveCamera();
            hasReset= false;
        }
        else if (hasReset)
        {
            // Gets the location of the player
            Vector2 targetDestination = new Vector2(playerRef.transform.position.x, playerRef.transform.position.z);
            transform.position = new Vector3(targetDestination.x, 0, targetDestination.y);
        }
    }

    private void OnMoveCamera()
    {
        // Calculates the forwards direction based off of surface normal then creates a new orentation using the LookRotation function
        Vector3 cross = Vector3.Cross(Camera.main.transform.right, transform.up);
        Quaternion surfaceOrientation = Quaternion.LookRotation(cross, transform.up);
        transform.rotation = surfaceOrientation;

        Vector3 moveDir = transform.forward * movementInput.y + transform.right * movementInput.x;
        transform.position += moveDir * moveSpeed * Time.deltaTime;
    }


    private void ResetCameraPos()
    {

        // Gets the location of the player
        Vector2 targetDestination = new Vector2(playerRef.transform.position.x, playerRef.transform.position.z);
        Vector2 currentPosition = new Vector2(transform.position.x, transform.position.z);

        float distanceToTarget = (currentPosition - targetDestination).magnitude;

        if (distanceToTarget >= 1f)
        {
            transform.position = new Vector3(targetDestination.x,0,targetDestination.y);
            hasReset = true;
        }
        return;
    }
      

    private void OnEnable()
    {
        input.Enable();
        input.Camera.Movement.performed += ctx => movementInput = ctx.ReadValue<Vector2>();
        input.Camera.Reset.performed += ctx => ResetCameraPos();
    }

    private void OnDisable()
    {
        input.Disable();
        input.Camera.Movement.performed -= ctx => movementInput = ctx.ReadValue<Vector2>();
        input.Camera.Reset.performed -= ctx => ResetCameraPos();
    }

}
