using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;
using UnityEngine.Rendering.PostProcessing;

[RequireComponent(typeof(SplineAnimate))]
[RequireComponent(typeof(NavMeshAgent))]
public class GuardSearchState : GuardBaseState
{


    private Vector3 lastKnownPlayerPosition;
    private Vector3 targetPosition;

    private bool checkingLastKnownPosition;

    private NavMeshAgent navMeshAgent;

    private void Awake()
    {

        navMeshAgent = GetComponent<NavMeshAgent>();

    }

    public override void EnterState(GuardStateManager manager)
    {
        Debug.Log("Searching");
        OnCheckLastKnownPosition();
    }

    public override void UpdateState(GuardStateManager manager)
    {
        // moves ai to the target destination
        navMeshAgent.SetDestination(targetPosition);

        float Distance = (transform.position - targetPosition).magnitude;

        if (Distance <= 0.5f)
        {
            //manager.PassTurn(); TODO SWITCH STATE

        }

    }

    // Called when the FOV code detects the player
    public void OnCheckLastKnownPosition()
    {

        lastKnownPlayerPosition = PlayerSingleton.Instance.transform.position;
        targetPosition = lastKnownPlayerPosition;

    }

}
