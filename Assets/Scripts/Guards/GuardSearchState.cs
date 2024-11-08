using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;
using UnityEngine.Rendering.PostProcessing;

[RequireComponent(typeof(SplineAnimate))]
[RequireComponent(typeof(NavMeshAgent))]
public class GuardSearchState : BaseState
{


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
        OnCheckLastKnownPosition();
    }

    public override void UpdateState(StateManager manager)
    {
        // moves ai to the target destination
        navMeshAgent.SetDestination(targetPosition);
    }

    // Called when the FOV code detects the player
    public void OnCheckLastKnownPosition()
    {


        lastKnownPlayerPosition = PlayerSingleton.Instance.transform.position;
        targetPosition = lastKnownPlayerPosition;

    }

}
