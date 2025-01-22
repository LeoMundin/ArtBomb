using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    #region Variables

    [SerializeField] private float _rotateSpeed = 1f;
    [SerializeField] private Transform _mainCameraTransform;

    private GameObject playerRef;
    private PlayerInput input;

    private Vector2 movementInput;


    [SerializeField] private float minFOV = 40f;
    [SerializeField] private float maxFOV = 60f;
    [SerializeField] private float sensitivity = 1f;
    [SerializeField] private float FOV;

    #endregion



    void Awake()
    {
        input = new PlayerInput();
    }


    private void Start()
    {
        playerRef = PlayerSingleton.Instance.playerObj;
    }


    void Update()
    {
        // Follow Player object.
        transform.position = playerRef.transform.position;

        // Rotate around the player on input.
        transform.RotateAround(transform.position, Vector3.up, _rotateSpeed * movementInput.x );

        FOV = Camera.main.fieldOfView;
        FOV += (input.Camera.Zoom.ReadValue<Vector2>().y * sensitivity) * -1;
        FOV = Mathf.Clamp(FOV, minFOV, maxFOV);
        Camera.main.fieldOfView = FOV;
    }



    #region Input Handling

    private void OnEnable()
    {
        input.Enable();
        input.Camera.Look.performed += ctx => movementInput = ctx.ReadValue<Vector2>();
    }

    private void OnDisable()
    {
        input.Disable();
        input.Camera.Look.performed -= ctx => movementInput = ctx.ReadValue<Vector2>();
    }

    #endregion

}
