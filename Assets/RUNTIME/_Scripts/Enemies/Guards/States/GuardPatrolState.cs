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

        

        if (!manager.hasSpawned)
        {

            Debug.Log("Patrol");

            manager._splineAnimator.MaxSpeed = manager._navAgent.speed / 2;

            manager.hasSpawned = true;

            

        }

    }

    public override void UpdateState(GuardStateManager manager)
    {
        manager._splineAnimator.Play();
        Patrol(manager);

    }

    /// <summary>
    /// Enemy patrols around an animated spline, returning to their last position if they
    /// enter this state having left patrol, or moving off patrol when a player is detected.
    /// </summary>
    void Patrol(GuardStateManager manager) 
    {

        // If guard has left patrol, moves them back to their last position on patrol before starting patrol spline
        if (manager._hasLeftPatrol)
        {

            ReturnToPatrol(manager);

        }

        if (manager._targetSpotted)
        {

            Debug.Log("switching state");

            manager.SwitchState(manager.searchState);

        }

    }

    private void ReturnToPatrol(GuardStateManager manager)
    {

        manager._navAgent.SetDestination(manager.lastPosOnPatrolPath);

        float distanceFromPatrol = (manager.transform.position - manager.lastPosOnPatrolPath).magnitude;
        if (distanceFromPatrol <= minDistanceFromDestination)
        {

            // Set spline settings before commencing patrol.
            manager._splineAnimator.enabled = true;
            manager._splineAnimator.MaxSpeed = manager._navAgent.speed / 2;
            manager._splineAnimator.Play();
            SoundManager.Playsound(SoundType.RobotWalk);

            manager._hasLeftPatrol = false;

            Debug.Log("Reset patrol pos");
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
