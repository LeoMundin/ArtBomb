using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class PlayerSprayCan : MonoBehaviour
{
    #region Variables

    private PlayerInput input;

    [SerializeField] private LayerMask mask;

    #endregion


    void Awake()
    {

        input = new PlayerInput();

        Cursor.lockState = CursorLockMode.Confined;


    }

    private void Update()
    {
        OnSprayCan();
    }

    public void OnSprayCan()
    {
        Vector3 mousePos = input.Player.Cursor.ReadValue<Vector2>();

        // casts ray from camera near plane, to mouse pos along the cameras frustum (its perspective lines)
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, mask))
        {
            if (input.Player.Select.IsPressed())
            {
                Destroy(hit.collider.gameObject);
                Debug.Log(hit.collider.name);    

            }
        }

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
