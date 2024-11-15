using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Windows;

public class PlayerDefaceState : PlayerBaseState
{
    #region Variables

    private PlayerInput input;
    private ScoreManager scoreManager;

    private bool inputPressed;

    [Header("Defacing settings")]
    [SerializeField] private LayerMask _defaceableLayer;
    [SerializeField] private GameObject _sprayEffect;
    [SerializeField] private float _sprayRadius = 3f;
    [SerializeField] private float _coolDownTime = 3f;

    #endregion


    void Awake()
    {
        input = new PlayerInput();

        Cursor.lockState = CursorLockMode.Confined;
    }

    private void Start()
    {
        scoreManager = GameManagerSingleton.Instance.gameObject.GetComponent<ScoreManager>();
    }

    public override void EnterState(PlayerStateManager manager)
    {
        // What to do when this entity is active
        Debug.Log("Spray can");
    }   

    public override void UpdateState(PlayerStateManager manager)
    {
        OnSpray();


    }

    void OnSpray()
    {

        Vector2 mousePos = input.Player.Cursor.ReadValue<Vector2>();

        // casts ray from camera near plane, to mouse pos along the cameras frustum (its perspective lines)
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, _defaceableLayer))
        {
            Debug.Log("Ray");
            if (!inputPressed && input.Player.Select.IsPressed() && Physics.CheckSphere(transform.position, _sprayRadius, _defaceableLayer))
            {
                inputPressed = true;
                StartCoroutine(Cooldown());

                Debug.Log("Pressed");
                transform.LookAt(hit.point);
                GameObject sprayInstance = Instantiate(_sprayEffect, new Vector3(transform.position.x + -0.5f, transform.position.y + 0.5f, transform.position.z), transform.rotation);
                Destroy(sprayInstance, 1.5f );
                Destroy(hit.collider.gameObject, 1);

                // increases the highScore on scoreManager
                Debug.Log("Add Score");
                scoreManager.highScore = ScoreObject.addScore(scoreManager.highScore);

            }

        }
    }

    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(_coolDownTime);
        inputPressed = false;
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }

}
