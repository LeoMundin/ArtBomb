using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Splines;

public class GuardPatrolState : GuardBaseState
{

    #region Variables

    private float minDistanceFromDestination = 0.5f;

    #endregion


    public override void EnterState(GuardStateManager manager) 
    {

        Debug.Log("Patrol");

        if (!manager.hasSpawned)
        {
            manager.hasSpawned = true;
            manager._splineAnimator.MaxSpeed = manager._navAgent.speed / 2;
            manager._splineAnimator.Play();
        }
    }

    public override void UpdateState(GuardStateManager manager)
    {

        if (manager._targetSpotted)
        {
            manager.SwitchState(manager.searchState);
        }

        // If guard has left patrol, moves them back to their last position on patrol before starting patrol spline
        if (manager._hasLeftPatrol)
        {

            manager._navAgent.SetDestination(manager.lastPosOnPatrolPath);

            float distanceFromPatrol = (manager.transform.position - manager.lastPosOnPatrolPath).magnitude;
            
            if (distanceFromPatrol <= minDistanceFromDestination)
            {

                
                // Set the spline animation speed to half the ai movement speed. Then play animator.
                manager._splineAnimator.enabled = true;
                manager._splineAnimator.MaxSpeed = manager._navAgent.speed / 2;
                manager._splineAnimator.Play();

                //manager._hasLeftPatrol = false;


            }

        }


    }

    public override void ExitState(GuardStateManager manager)
    {

        // Stops spline and saves current position for later
        manager._hasLeftPatrol = true;
        manager._splineAnimator.enabled = false;
        manager.lastPosOnPatrolPath = manager.transform.position;
        Debug.Log("Exiting Patrol");
    }

}
