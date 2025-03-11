using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

public class GuardSearchState : GuardBaseState
{

    /// <summary>
    /// Constructs this class passing the context to the base constructor.
    /// </summary>
    /// <param name="context"> class containing variables needed by guard states. </param>
    public GuardSearchState(GuardStateContext context) : base(context) { }


    #region Variables

    private Vector3 detectedTargetLastKnownPosition;
    private Queue<Vector3> gridCornerPositions;
    private bool gridSearchRequired = false;
    private GameObject stateEffect;

    #endregion

    public override void EnterState()
    {

        // Stores a navigable last known position for the detected target, then navigates to that point.
        detectedTargetLastKnownPosition = GenerateNearestNavigablePositionFromTarget(context.detectedTargetTransform.position);
        context.navAgent.SetDestination(detectedTargetLastKnownPosition);

        //Creates the "searching" particle effect on the guard
        stateEffect = GameObject.Instantiate(context.searchEffect, context.guardMeshTransform.position + new Vector3(0,2.5f,0), Quaternion.identity, context.guardMeshTransform);
    }


    public override void UpdateState()
    {

 
        if (gridSearchRequired)
        {
            SearchGridArea();
        }
        else
        {

            // TODO: Play fov cone increase animation.

            InvestigateDetectedPosition();

            // TODO: Stop and look around

        }
    }

    public override void TransitionState()
    {
        // TODO: reset vision cone
        GameObject.Destroy(stateEffect);
    }

    public override void HandleTransitions()
    {
        context.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Patrol);
    }


    /// <summary>
    /// Move to the search target; Generate a grid area to search.
    /// </summary>
    private void InvestigateDetectedPosition()
    {

        float distanceFromSearchPosition = Vector3.Distance(context.guardMeshTransform.position, detectedTargetLastKnownPosition);
        if (distanceFromSearchPosition <= context.DESTINATION_ACCEPTANCE_RANGE)
        {

            gridCornerPositions = GenerateSearchGrid();
            gridSearchRequired = true;

        }

    }


    /// <summary>
    /// Iterates through all the positions in the search grid, removing each location as the guard reaches them.
    /// </summary>
    private void SearchGridArea()
    {

        if (gridCornerPositions.Count > 0)
        {

            // Move to the next grid corner
            context.navAgent.SetDestination(gridCornerPositions.Peek());
            float distanceFromGridCorner = Vector3.Distance(context.guardMeshTransform.position, gridCornerPositions.Peek());
            if (distanceFromGridCorner <= context.DESTINATION_ACCEPTANCE_RANGE)
            {

                // TODO: Stop moving and look around

                // Remove the topmost grid corner to begin searching next corner.
                gridCornerPositions.Dequeue();

                Debug.Log("Corner searched!");

            }

        }
        else
        {
            HandleTransitions();
        }
    }


    /// <summary>
    /// Creates four navigable positions in a grid around the AI mesh
    /// </summary>
    /// <returns>A Queue of navigable positions in a grid around the AI</returns>
    private Queue<Vector3> GenerateSearchGrid()
    {

        Vector3 currentGuardPosition = context.guardMeshTransform.position;

        // Generate grid corners.
        Vector3 front = GenerateNearestNavigablePositionFromTarget(currentGuardPosition + new Vector3(0, 0, context.GRID_SEARCH_RANGE));
        Debug.Log("front = " +front);
        Vector3 back  = GenerateNearestNavigablePositionFromTarget(currentGuardPosition + new Vector3(0, 0, -context.GRID_SEARCH_RANGE));
        Debug.Log("back = " + back);
        Vector3 left  = GenerateNearestNavigablePositionFromTarget(currentGuardPosition + new Vector3(context.GRID_SEARCH_RANGE, 0, 0));
        Debug.Log("left = " + left);
        Vector3 right = GenerateNearestNavigablePositionFromTarget(currentGuardPosition + new Vector3(-context.GRID_SEARCH_RANGE, 0, 0));
        Debug.Log("right = " + right);

        // Add the navigable positions to the search grid.
        Queue<Vector3> searchGridQueue = new Queue<Vector3>();
        searchGridQueue.Enqueue(front);
        searchGridQueue.Enqueue(back);
        searchGridQueue.Enqueue(left);
        searchGridQueue.Enqueue(right);

        return searchGridQueue;

    }


    /// <summary>
    /// samples a position near to the target position until a naviable position near the target has been found.
    /// </summary>
    /// <param name="targetPosition">The position which the AI needs to navigate towards.</param>
    /// <returns>A navigable position near the target position</returns>
    private Vector3 GenerateNearestNavigablePositionFromTarget(Vector3 targetPosition)
    {

        NavMeshHit navHitInfo;
        for (int i = 0; i < 100; i++)
        {
            
            if (NavMesh.SamplePosition(targetPosition, out navHitInfo, context.GRID_SEARCH_RANGE, NavMesh.AllAreas))
            {
                return navHitInfo.position;
            }
        }
        Debug.Log("Failed to find Spot");
        return Vector3.zero;

    }
}
