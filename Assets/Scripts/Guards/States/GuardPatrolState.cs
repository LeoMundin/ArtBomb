using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Splines;

[RequireComponent(typeof(SplineAnimate))]
[RequireComponent(typeof(NavMeshAgent))]
public class GuardPatrolState : GuardBaseState
{

    #region Variables

    [SerializeField] private float _patrolDuration = 3f;

    private Vector3 lastPositionOnPatrolPath;

    private SplineAnimate splineAnimator;
    private NavMeshAgent navMeshAgent;
    public bool hasLeftPath;
    public bool patrolling;

    #endregion


    private void Awake()
    {
        // instantiate variables
        navMeshAgent = GetComponent<NavMeshAgent>();
        splineAnimator = GetComponent<SplineAnimate>();

        // slow walk speed while on patrol
        splineAnimator.MaxSpeed = navMeshAgent.speed / 3;

        // Error checking if no path is attached to spline animator
        if (splineAnimator.splineContainer == null) 
            Debug.LogError(string.Format("{0} has no spline attached to its Spline Animator. Attach a spline container", gameObject.name));

    }

    public override void EnterState(GuardStateManager manager) 
    {

    }

    public override void UpdateState(GuardStateManager manager)
    {

     

        // if not currently on the path. enemy moves to the path and follows it
        if (hasLeftPath)
        {

            navMeshAgent.SetDestination(lastPositionOnPatrolPath);

            float distanceFromPath = (transform.position - lastPositionOnPatrolPath).magnitude;

            if (distanceFromPath <= 0.5f)
            {

                hasLeftPath = false;
                //manager.PassTurn(); TODO - SWITCH STATE

            }
        }
        // if already on patrol path, patrols for a set time before passing turn
        else if (!hasLeftPath && !patrolling) 
        {
        
            patrolling = true;

            
            Debug.Log("Patrolling");
                
            StartCoroutine(Patrol(manager));
        }
        else
        {
            splineAnimator.Pause();
        }


    }


    IEnumerator Patrol(GuardStateManager manager)
    {
        splineAnimator.Play();

        yield return new WaitForSeconds(_patrolDuration);

        //manager.PassTurn();  TODO - SWITCH STATE

        patrolling = false;

        yield break;
    }

    // When player is detected by FOV, current position on path is saved and switches to search state.
    public void PlayerDetected(GuardStateManager manager)
    {

        splineAnimator.Pause();
        lastPositionOnPatrolPath = transform.position;
        hasLeftPath = true;

        manager.SwitchState(manager.searchState);

    }


}
