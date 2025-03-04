using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Rendering.LookDev;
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

    private Vector3 naviablePointNearTargetPosition;

    private bool searchingGridArea = false;
    private Queue<Vector3> gridCorners;

    private const float MIN_DISTANCE_FROM_SEARCH_TARGET = 1.5f;
    private const float SEARCH_RANGE = 5f;

    #endregion

    public override void EnterState()
    {

        Debug.Log("Searching");

        // Gets a navigable point near the target and moves towards it.
        naviablePointNearTargetPosition = GenerateNearestNavigablePositionFromTarget(context.fovTargetTransform.position);
        context.navAgent.SetDestination(naviablePointNearTargetPosition);
        
    }


    public override void UpdateState()
    {


        if (!searchingGridArea)
        {

            // TODO: Play fov cone increase animation.
            
            InvestigateSearchTarget();

            // TODO: Stop and look around


        }
        else
        {

            
            SearchGridArea();

       
        }
    }

    public override void TransitionState()
    {
        // TODO: reset vision cone
    }


    public override void HandleTransitions()
    {
        context.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Patrol);
    }


    /// <summary>
    /// Move to the search target; Generate a grid area to search.
    /// </summary>
    private void InvestigateSearchTarget()
    {

       

        float distanceFromSearchPosition = Vector3.Distance(context.meshTransform.position, naviablePointNearTargetPosition);
        if (distanceFromSearchPosition <= MIN_DISTANCE_FROM_SEARCH_TARGET)
        {

            gridCorners = GenerateSearchGrid();
            searchingGridArea = true;

        }
    }


    /// <summary>
    /// Iterates through all the positions in the search grid, removing each location as the guard reaches them.
    /// </summary>
    private void SearchGridArea()
    {

        
        if (gridCorners.Count > 0)
        {

            // Move to the next position in the search grid; Then remove that position from the search grid when the guard has reached it.
            context.navAgent.SetDestination(gridCorners.Peek());
            float distanceFromSearchPosition = Vector3.Distance(context.meshTransform.position, gridCorners.Peek());
            Debug.Log(context.navAgent.destination);
            if (distanceFromSearchPosition <= MIN_DISTANCE_FROM_SEARCH_TARGET)
            {

                // TODO: Stop moving and look around

                gridCorners.Dequeue();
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

        Vector3 meshPosition = GenerateNearestNavigablePositionFromTarget(context.meshTransform.position);

        // Generate grid corners.
        Vector3 front = GenerateNearestNavigablePositionFromTarget(meshPosition + new Vector3(0, 0, SEARCH_RANGE));
        Vector3 back  = GenerateNearestNavigablePositionFromTarget(meshPosition + new Vector3(0, 0, -SEARCH_RANGE));
        Vector3 left  = GenerateNearestNavigablePositionFromTarget(meshPosition + new Vector3(SEARCH_RANGE, 0, 0));
        Vector3 right = GenerateNearestNavigablePositionFromTarget(meshPosition + new Vector3(-SEARCH_RANGE, 0, 0));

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

        for (int i = 0; i < 30; i++)
        {
            NavMeshHit hit;
            if (NavMesh.SamplePosition(targetPosition, out hit, 1.0f, NavMesh.AllAreas))
            {
                return hit.position;
            }
        }

        return Vector3.zero;

    }



}
