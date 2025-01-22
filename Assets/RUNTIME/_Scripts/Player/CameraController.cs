using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{

    #region Variables

    [SerializeField] private float _rotateSpeed = 1f;

    private GameObject playerRef;
    private PlayerInput input;

    private Vector2 movementInput;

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
