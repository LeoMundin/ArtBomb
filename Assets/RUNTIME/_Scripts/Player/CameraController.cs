using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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
    [SerializeField] private Slider mSlider;
    [SerializeField, Range(0f, 1f)] private float shakeIntensity = 1f;
    public float shakeDuration = 1f;
    public bool isShaking;
    #endregion



    void Awake()
    {
        input = new PlayerInput();
        isShaking = false;
    }


    private void Start()
    {
        //mSlider.maxValue = 1000f;
        //mSlider.minValue = 0.5f;
        //mSlider.value = _rotateSpeed;
        playerRef = PlayerSingleton.Instance.playerObj;
    }


    void Update()
    {
        _rotateSpeed = mSlider.value;
        // Follow Player object.
        transform.position = playerRef.transform.position;

        // Rotate around the player on input.
        transform.RotateAround(transform.position, Vector3.up, _rotateSpeed * movementInput.x );
        Debug.Log(movementInput);
        FOV = Camera.main.fieldOfView;
        FOV += (input.Camera.Zoom.ReadValue<Vector2>().y * sensitivity) * -1;
        FOV = Mathf.Clamp(FOV, minFOV, maxFOV);
        Camera.main.fieldOfView = FOV;

        if (isShaking)
        {
            StartCoroutine(shakeRoutine());
        }
    }

    IEnumerator shakeRoutine()
    {
        Vector3 camPos = _mainCameraTransform.position;
        _mainCameraTransform.position = camPos + Random.insideUnitSphere * shakeIntensity;
        yield return new WaitForSeconds(shakeDuration);
        isShaking = false;
        _mainCameraTransform.position = camPos;
    }

    #region Input Handling

    private void OnEnable()
    {
        input.Enable();
        input.Camera.Look.performed += ctx => movementInput = ctx.ReadValue<Vector2>();
        input.Camera.LookMouse.performed += ctx => movementInput = ctx.ReadValue<Vector2>();
    }


    private void OnDisable()
    {
        input.Disable();
        input.Camera.Look.performed -= ctx => movementInput = ctx.ReadValue<Vector2>();
        input.Camera.LookMouse.performed -= ctx => movementInput = ctx.ReadValue<Vector2>();
    }

    #endregion

}
