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

    /// Tests

    public bool checkingLastKnownPosition;
    public bool onRoute = false;

    ///


    public Vector3 lastPositionOnPatrolRoute;

    private Transform lastKnownPlayerTransfrom;
    private SplineAnimate splineAnimator;
    private NavMeshAgent navMeshAgent;


    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        splineAnimator = GetComponent<SplineAnimate>();

        splineAnimator.MaxSpeed = navMeshAgent.speed / 3;

        // Error checking if no path is attached to spline animator
        if (splineAnimator.splineContainer == null) Debug.LogError(string.Format("{0} has no spline attached to its Spline Animator. Attach a spline container", gameObject.name));

    }

    public override void EnterState(StateManager manager) 
    {


    }

    public override void UpdateState(StateManager manager)
    {

    

        if (onRoute) 
        {

            navMeshAgent.SetDestination(lastPositionOnPatrolRoute);

            float Distance = (transform.position - lastPositionOnPatrolRoute).magnitude;

            if ( Distance <= 2)
            {
                splineAnimator.Play();
                checkingLastKnownPosition = false;
                onRoute = false;
            }

        }

    }


    public void OnCheckLastKnownPosition()
    {
        
        if (!checkingLastKnownPosition)
        {
            Debug.Log("Checking");
            lastKnownPlayerTransfrom = PlayerSingleton.Instance.transform;  
            checkingLastKnownPosition = true;
        }

        splineAnimator.Pause();
        lastPositionOnPatrolRoute = transform.position;

        navMeshAgent.SetDestination(lastKnownPlayerTransfrom.position);


    }

}
