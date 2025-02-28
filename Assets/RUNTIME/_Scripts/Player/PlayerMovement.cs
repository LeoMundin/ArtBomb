using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Windows;

public class PlayerMovement : MonoBehaviour
{
    #region veriables

    private PlayerInput input;

    [SerializeField] private GameObject destinationMarker;
    [SerializeField] private NavMeshAgent navAgent;
    [SerializeField] private float pathHeight;
    [SerializeField] private float maxTravelRange;
    [SerializeField] private LineRenderer pathLineRenderer;
    [SerializeField] private Material pathMaterial;
    [SerializeField] private LayerMask nonNavigable;
    [SerializeField] Animator playerAnimator;
    private Vector3 playerdestination;

    

    private bool destinationSelected;
    private Vector3 mousePos;

    #endregion
    void Awake()
    {
        input = new PlayerInput();

        // excludes all layers except the chosen layer
        nonNavigable = ~nonNavigable;
    }
    private void Update()
    {

        {
            // Check if the agent has stopped moving based on its velocity
            if (navAgent.velocity.magnitude < 0.01f) // You can adjust this threshold for sensitivity
            {
                // If the agent has stopped, trigger the "IsStopped" animation
                playerAnimator.SetBool("IsWalking", false);
                playerAnimator.SetBool("IsStopped", true);
            }
            else
            {
                // If the agent is moving, trigger the "IsWalking" animation
                playerAnimator.SetBool("IsWalking", true);
                playerAnimator.SetBool("IsStopped", false);
            }
        }
    }
    // Update is called once per frame
    void LateUpdate()
    {

         UpadatePathRenderer();

    }


    public void OnMove()
    {


        if (!destinationSelected)
        {

            
            RaycastHit hit;
            if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePos), out hit, Mathf.Infinity, nonNavigable))
            {

                // Enable marker.
                destinationSelected = true;
                destinationMarker.transform.position = hit.point;
                destinationMarker.SetActive(true);
               // playerAnimator.SetBool("IsStopped", false);
             //   playerAnimator.SetBool("IsWalking", true);
                // Move to location.
                navAgent.SetDestination( hit.point);
                playerdestination = hit.point;
                Debug.Log("PLAYER DESTINATION" + playerdestination);
                Debug.Log(transform.position);
                //              playerAnimator.SetBool("IsWalking", false );
                //             playerAnimator.SetBool("IsStopped", true);

                // Enable path line.
                pathLineRenderer.enabled = true;

                // Play Audio.
                //soundmanager.playsound(soundtype.playerwalk)

                StartCoroutine(MovementCooldown());

            }

        }

    }


    private void UpadatePathRenderer()
    {

        Vector3[] pathCorners = navAgent.path.corners;
        
        // Create as many points on line renderer as there are corners in AI path.
        pathLineRenderer.positionCount = pathCorners.Length;
        pathLineRenderer.SetPosition(0, (pathCorners[0] + new Vector3(0, pathHeight, 0)));

        for (int i = 1; i < pathCorners.Length; i++)
        {
            pathLineRenderer.SetPosition(i, (pathCorners[i] + new Vector3(0, pathHeight, 0)));
        }

    }


    IEnumerator MovementCooldown()
    {
        yield return new WaitForSeconds(.5f);
        destinationMarker.SetActive(false);
        pathLineRenderer.enabled = false;
        destinationSelected = false;
        Debug.Log(transform.position);

    }




    private void OnEnable()
    {
        input.Enable();
        input.Player.Move.performed += ctx => OnMove();
        input.Player.Cursor.performed += ctx => mousePos = ctx.ReadValue<Vector2>();
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.Move.performed -= ctx => OnMove();
        input.Player.Cursor.performed -= ctx => mousePos = ctx.ReadValue<Vector2>();
    }
}
