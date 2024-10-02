using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Windows;


[RequireComponent(typeof(NavMeshAgent))]
public class PlayerLocomotion : MonoBehaviour
{
    #region Variables


    private PlayerInput input;
    private NavMeshAgent agent;

    [Tooltip("GameObject for the players target destidnation")]
    [SerializeField] private Transform tartget;

    [Tooltip("Mask for any walls or objects that the player does not want to walk on")]
    [SerializeField] private LayerMask mask;


    #endregion


    void Awake()
    {

        input = new PlayerInput();

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;

        // excludes all layers except the chosen layer
        mask = ~mask;

        agent = GetComponent<NavMeshAgent>();

    }


    void Update()
    {

        Vector3 mousePos = input.Player.Cursor.ReadValue<Vector2>();

        // casts ray from camera near plane, to mouse pos along the cameras frustum (its perspective lines)
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, mask))
        {

            // Keeps the target where the mouse is in the world
            tartget.position = hit.point;

            if (input.Player.Move.IsPressed())
            {

                // moves player to target
                agent.SetDestination(hit.point);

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
