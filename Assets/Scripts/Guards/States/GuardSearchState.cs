using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;
using UnityEngine.Rendering.PostProcessing;

[RequireComponent(typeof(SplineAnimate))]
public class GuardSearchState : GuardBaseState
{

    #region Variables

    private Vector3 lastPosOnPatrolPath;
    private Vector3 lastKnownPlayerPos;
    private Vector3 navTarget;

    private bool searchingForPlayer;

    private float minDistanceFromDestination = 0.5f;

    #endregion


    public override void EnterState(GuardStateManager manager)
    {

        CheckPlayerPosition(manager);

    }

    public override void UpdateState(GuardStateManager manager)
    {
        // Sets the current nav target as the ai destination.
        manager._navAgent.SetDestination(navTarget);

        float distanceFromNavTarget = (manager.transform.position - navTarget).magnitude;

        // Move to target destination until within the minimum distance range.
        if (distanceFromNavTarget <= minDistanceFromDestination)
        {

            float distanceFromPlayer = (manager.transform.position - PlayerSingleton.Instance.transform.position).magnitude;

            // If searching for a player, then seach the detination area. Otherwise return to patrol
            if (searchingForPlayer && distanceFromPlayer < manager._attackRange)
            {
                manager.SwitchState(manager.attackState);
            }
            else if (searchingForPlayer)
            {

                SearchArea();
                searchingForPlayer = false;
                navTarget = lastPosOnPatrolPath;

            }
            
            else
            {

                manager.SwitchState(manager.patrolState);

            }

        }

    }

    private void CheckPlayerPosition(GuardStateManager manager)
    {

        // Pause the path patrolling
        manager._splineAnimator.Pause();

        // Save current position on patrol path.
        lastPosOnPatrolPath = manager.transform.position;

        // Save the current pos of the player and set that as the navigation target.
        lastKnownPlayerPos = PlayerSingleton.Instance.transform.position;
        navTarget = lastKnownPlayerPos;

        searchingForPlayer = true;

    }

    public override void ExitState(GuardStateManager manager)
    {

    }

    private void SearchArea()
    {

        Debug.Log("Searching Area");
        // TODO
    }

}
