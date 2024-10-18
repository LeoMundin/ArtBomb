using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Windows;


[RequireComponent(typeof(NavMeshAgent))]
public class PlayerLocomotion : MonoBehaviour
{

    #region Variables

    public bool inputPressed;
    private PlayerInput input;
    private NavMeshAgent agent;
    private PlayerStateManager StateManager;

    [SerializeField] private GameObject waypointMarker;

    [Tooltip("GameObject for the players target destidnation")]
    [SerializeField] private Transform tartget;

    [Tooltip("Mask for any walls or objects that the player does not want to walk on")]
    [SerializeField] private LayerMask mask;

    [Header("Path")]

    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private float maxTravelDistabce = 15f;
    [SerializeField] private Material targetMat;
    [SerializeField] private UnityEngine.Color validColour;
    [SerializeField] private UnityEngine.Color inValidColour;


    #endregion


    void Awake()
    {

        input = new PlayerInput();

        Cursor.lockState = CursorLockMode.Confined;

        // excludes all layers except the chosen layer
        mask = ~mask;

        agent = GetComponent<NavMeshAgent>();
        StateManager = GetComponent<PlayerStateManager>();

    }

    private void Update()
    {
        waypointMarker.SetActive(false);

        if (StateManager.currentState == StateManager.moveState)
        {
            
            waypointMarker.SetActive(true);

        }

    }

    public void OnMove()
    {

        if (inputPressed)
        {
            agent.isStopped = false;
            if (CalculatePath() < 1)
            {
                inputPressed = false;
                GameManagerSingleton.Instance.managerObject.GetComponent<TurnManager>().OnProgressTurnOrder();  
            }

        }



        Vector3 mousePos = input.Player.Cursor.ReadValue<Vector2>();

        // casts ray from camera near plane, to mouse pos along the cameras frustum (its perspective lines)
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;
    
        if (Physics.Raycast(ray, out hit, Mathf.Infinity, mask) && !inputPressed)
        {

            tartget.position = hit.point;

            agent.isStopped = true;
            agent.SetDestination(hit.point);

            if (CalculatePath() <= maxTravelDistabce)
            {
                targetMat.color = validColour;

                if (input.Player.Select.IsPressed())
                {
                    inputPressed = true;    
                }
            }
            else
            {
                targetMat.color = inValidColour;
            }

        }


  


    }



    private float CalculatePath()
    {
        // creates an array of the calculated path points
        Vector3[] corners = agent.path.corners;
        float fullDistance = 0f;

        //creates as many points on path as there are corners in ai path
        lineRenderer.positionCount = corners.Length;
        lineRenderer.SetPosition(0, corners[0]);

        for (int i = 1; i < corners.Length; i++)
        {
            lineRenderer.SetPosition(i, corners[i]);
            fullDistance += Vector3.Distance(corners[i -1], corners[i]);
        }

        // returns the collated path length
        return fullDistance;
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
