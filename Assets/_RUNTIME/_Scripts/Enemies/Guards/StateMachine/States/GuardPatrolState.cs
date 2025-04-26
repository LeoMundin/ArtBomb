using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardPatrolState : GuardBaseState
{

    /// <summary>
    /// Constructs this class passing the context to the base constructor.
    /// </summary>
    /// <param name="context"> class containing variables needed by guard states. </param>
    public GuardPatrolState(GuardStateContext context) : base(context) { }


    #region Variables

    private Queue<Vector3> patrolCheckpoints;

    #endregion


    public override void EnterState() 
    {

        Debug.Log("Patrolling");

        // Get an instance of the patrol checkpoints for readability.
        patrolCheckpoints = context.patrolCheckpoints;

        // Update the vision cones colour to reflect its status
        context.fovMeshRenderer.material.color = context.fovRenderer.fovConeInactiveColour;

    }

    public override void UpdateState()
    {

        HandleTransitions();

        Patrol();

    }

    public override void TransitionState(){}
    public override void HandleTransitions(){}


    /// <summary>
    /// Cycles through the queue of partol points, moving to each one, looking around every now and then.
    /// </summary>
    private void Patrol()
    {
        if (!context.animatorController.investigatingFlag) 
        {

            context.navAgent.isStopped = false;

            // Move to topmost checkpoint in the queue.
            context.navAgent.SetDestination(patrolCheckpoints.Peek());

            float distanceFromCheckpoint = Vector3.Distance(context.guardMeshTransform.position, patrolCheckpoints.Peek());
            if (distanceFromCheckpoint < context.DESTINATION_ACCEPTANCE_RANGE)
            {

                if (Random.Range(0, 100) <= context.LOOK_AROUND_CHANCE)
                {

                    Debug.Log("Looking around");
                    context.navAgent.isStopped = true;
                    context.animatorController.TriggerInvestigate();

                }

                // Move top most checkpoint to bottom of the queue.
                patrolCheckpoints.Enqueue(patrolCheckpoints.Dequeue());

            }
        }
        

    }



}
