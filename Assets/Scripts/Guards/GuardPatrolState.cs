using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Splines;

[RequireComponent(typeof(SplineAnimate))]
[RequireComponent(typeof(NavMeshAgent))]
public class GuardPatrolState : BaseState
{


    private Vector3 positionOnPatrolPath;
    private Vector3 lastKnownPlayerPosition;
    private Vector3 targetPosition;

    private bool checkingLastKnownPosition;

    private SplineAnimate splineAnimator;
    private NavMeshAgent navMeshAgent;


    private void Awake()
    {

        navMeshAgent = GetComponent<NavMeshAgent>();
        splineAnimator = GetComponent<SplineAnimate>();

        splineAnimator.MaxSpeed = navMeshAgent.speed / 3;

        // Error checking if no path is attached to spline animator
        if (splineAnimator.splineContainer == null) 
            Debug.LogError(string.Format("{0} has no spline attached to its Spline Animator. Attach a spline container", gameObject.name));

    }

    public override void EnterState(StateManager manager) 
    {


    }

    public override void UpdateState(StateManager manager)
    {

        navMeshAgent.SetDestination(targetPosition);

        float Distance = (transform.position - targetPosition).magnitude;

        if (Distance <= 0.5f)
        {

            if (checkingLastKnownPosition)
            {
                Debug.Log("Position checked");
                checkingLastKnownPosition = false;
            }
            else
            {
                manager.PassTurn();
                splineAnimator.Play();
            }

        }

    }

    // Called when the FOV code detects the player
    public void OnCheckLastKnownPosition()
    {

        splineAnimator.Pause();
        positionOnPatrolPath = transform.position;

        lastKnownPlayerPosition = PlayerSingleton.Instance.transform.position;
        targetPosition = lastKnownPlayerPosition;

        checkingLastKnownPosition = true;

    }

}
