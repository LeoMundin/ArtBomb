using System.Collections.Generic;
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

    private bool searchingArea;
    private Queue<Vector3> searchGrid;

    private const float MIN_DISTANCE_FROM_SEARCH_TARGET = 1.5f;
    private const float SEARCH_RANGE = 3f;

    #endregion


    public override void EnterState()
    {
        // Move to search Target
        context.navAgent.SetDestination(context.targetSearchPosition);
    }


    public override void UpdateState()
    {
        if (!searchingArea)
        {
            float distanceFromSearchPosition = Vector3.Distance(context.meshTransform.position, context.targetSearchPosition);
            if (distanceFromSearchPosition <= MIN_DISTANCE_FROM_SEARCH_TARGET)
            {

                searchGrid = GenerateSearchGrid();

                searchingArea = true;

            }
        }
        else
        {
            if (searchGrid.Count > 0)
            {
                // increase vision cone



                // Move to next position in the search grid.
                context.navAgent.SetDestination(searchGrid.Peek());

                float distanceFromSearchPosition = Vector3.Distance(context.meshTransform.position, context.targetSearchPosition);
                if (distanceFromSearchPosition <= MIN_DISTANCE_FROM_SEARCH_TARGET)
                {

                    locationsToSearch.Dequeue();

                }

            }

        }


    }

    public override void TransitionState()
    {
        // reset vision cone
    }


    /// <summary>
    /// moves to the search position, then creates a grid for it to search before returning to patrol.
    /// </summary>
    private void InvestigateLocation(GuardStateMachine manager)
    {

        // Initial search 
        if (!searchingArea)
        {

            manager._navAgent.SetDestination(searchTargetPos);

            if (Vector3.Distance(manager.transform.position, searchTargetPos) <= minDistanceFromDestination)
            {

                GenerateSearchArea(manager);

                searchingArea = true;

            }

        }
        // Grid search
        else
        {

            // When there are no more search points left, return to patrol
            if (locationsToSearch.Count == 0)
            {
                searchingArea = false;
                manager.SwitchState(manager.patrolState);
            }

            // Move to next search location then remove it once it has been searched
            manager._navAgent.SetDestination(locationsToSearch.Peek());
            if (Vector3.Distance(manager.transform.position, locationsToSearch.Peek()) <= minDistanceFromDestination)
            {

                locationsToSearch.Dequeue();

            }

        }

    }


    private Queue<Vector3> GenerateSearchGrid()
    {

        Vector3 meshPosition = context.meshTransform.position;

        // Generate grid corners.
        Vector3 front = GenerateNearestNavigablePositionFromTarget(meshPosition + new Vector3(0, 0, SEARCH_RANGE));
        Vector3 back  = GenerateNearestNavigablePositionFromTarget(meshPosition + new Vector3(0, 0, -SEARCH_RANGE));
        Vector3 left  = GenerateNearestNavigablePositionFromTarget(meshPosition + new Vector3(SEARCH_RANGE, 0, 0));
        Vector3 right = GenerateNearestNavigablePositionFromTarget(meshPosition + new Vector3(-SEARCH_RANGE, 0, 0));


        Queue<Vector3> searchGridQueue = new Queue<Vector3>();

        searchGridQueue.Enqueue(front);
        searchGridQueue.Enqueue(back);
        searchGridQueue.Enqueue(left);
        searchGridQueue.Enqueue(right);

        return searchGridQueue;

    }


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
