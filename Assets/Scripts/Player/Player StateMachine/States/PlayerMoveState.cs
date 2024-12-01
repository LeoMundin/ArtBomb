using UnityEngine;
using UnityEngine.AI;


[RequireComponent(typeof(NavMeshAgent))]
public class PlayerMoveState : PlayerBaseState
{

    #region Variables


    private PlayerStateManager pm;

    private bool destinationSelected;

    // WAYPOINT
    private GameObject destinationMarker;
    private LayerMask nonNavigableLayer;

    // PATH
    private UnityEngine.Color inTravelRangeColour;
    private UnityEngine.Color outTravelRangeColour;
    private LineRenderer pathLineRenderer;
    private Material pathMaterial;
    private float maxTravelRange = 15f;
    private float pathHeight = 0.5f;

    #endregion


    public override void EnterState(PlayerStateManager manager) 
    {

        pm = manager;

        // Store references to variables on the state manager 
        // THIS IF FOR READABILITY NOT FUNCTIONALITY
        destinationMarker = pm._destinationMarker;
        nonNavigableLayer = pm._nonNavigableLayer;

        inTravelRangeColour = pm._inTravelRangeColour;
        outTravelRangeColour = pm._outTravelRangeColour;
        pathLineRenderer = pm._pathLineRenderer;
        pathMaterial = pm._pathMaterial;
        maxTravelRange = pm._maxTravelRange;
        pathHeight = pm._pathHeight;    


        // excludes all layers except the chosen layer
        nonNavigableLayer = ~nonNavigableLayer;

        pathLineRenderer.enabled = true;
    }

    public override void UpdateState(PlayerStateManager manager)
    {
        destinationMarker.SetActive(false);

        if (pm.currentState == pm.moveState)
        {

            destinationMarker.SetActive(true);

        }


        float distanceFromTargetDestination = (pm.transform.position - pm.navAgent.destination).magnitude;

        if (distanceFromTargetDestination <= 0.5f && destinationSelected)
        {

            //manager.PassTurn(); TODO - SWITCH STATE
            pm.navAgent.isStopped = true;
            destinationSelected = false;

        }
        else if (!destinationSelected)
        {
            OnMove(manager);

        }


    }

    public override void ExitState(PlayerStateManager manager)
    {
        destinationMarker.SetActive(false);
        pathLineRenderer.enabled = false;
    }

    public void OnMove(PlayerStateManager manager)
    {

      

        // Draws the player path
        OnDrawPath();

        Vector3 mousePos = pm.input.Player.Cursor.ReadValue<Vector2>();

        // casts ray from camera near plane, to mouse pos along the cameras frustum (its perspective lines)
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, nonNavigableLayer))
        {

            pm.navAgent.isStopped = true;

            destinationMarker.transform.position = hit.point;
            pm.navAgent.SetDestination(hit.point);

            if (CalculatePath() <= maxTravelRange && pm.input.Player.Select.IsPressed())
            {
                destinationSelected = true;
                pm.navAgent.isStopped = false;
            }
        }




    }

    private float CalculatePath()
    {
        // creates an array of the calculated path points
        Vector3[] corners = pm.navAgent.path.corners;
        float fullDistance = 0f;

        //creates as many points on path as there are corners in ai path
        pathLineRenderer.positionCount = corners.Length;
        pathLineRenderer.SetPosition(0, (corners[0] + new Vector3(0, pathHeight, 0)));

        for (int i = 1; i < corners.Length; i++)
        {
            pathLineRenderer.SetPosition(i, (corners[i] + new Vector3(0, pathHeight, 0)));
            fullDistance += Vector3.Distance(corners[i - 1], corners[i]);
        }


        // returns the collated path length
        return fullDistance;

    }

    void OnDrawPath()
    {
        if (CalculatePath() <= maxTravelRange)
        {
            pathMaterial.color = inTravelRangeColour;
        }
        else
        {
            pathMaterial.color = outTravelRangeColour;
        }
    }

}
