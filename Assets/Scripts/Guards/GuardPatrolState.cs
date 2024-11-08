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

    #region Variables

    private Vector3 positionOnPatrolPath;

    private SplineAnimate splineAnimator;
    private NavMeshAgent navMeshAgent;

    #endregion


    private void Awake()
    {
        // instantiate variables
        navMeshAgent = GetComponent<NavMeshAgent>();


    }

    public override void EnterState(StateManager manager) 
    {


    }

    public override void UpdateState(StateManager manager)
    {

        navMeshAgent.SetDestination(positionOnPatrolPath);

        float Distance = (transform.position - positionOnPatrolPath).magnitude;

        if (Distance <= 0.5f)
        {
            manager.PassTurn();
            splineAnimator.Play();
        }

    }

    // When player is detected by FOV, current position on path is saved and switches to search state.
    public void PlayerDetected(GuardStateManager manager)
    {

        splineAnimator.Pause();
        positionOnPatrolPath = transform.position;

        manager.SwitchState(manager.searchState);

    }


}
