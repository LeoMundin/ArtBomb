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

    private const float MIN_DISTANCE_FROM_CHECKPOINT = 1.5f;
    private const int LOOK_AROUND_CHANCE = 50;

    #endregion

    public override void EnterState() 
    {

        Debug.Log("Patrolling");

        patrolCheckpoints = context.patrolCheckpoints;

    }

    public override void UpdateState()
    {

        HandleTransitions();

        // Move to topmost checkpoint in the queue.
        context.navAgent.SetDestination(patrolCheckpoints.Peek());

        float distanceFromCheckpoint = Vector3.Distance(context.meshTransform.position, patrolCheckpoints.Peek());
        if (distanceFromCheckpoint < MIN_DISTANCE_FROM_CHECKPOINT)
        {
            
            if(Random.Range(0, 100) <= LOOK_AROUND_CHANCE)
            {
                // Look Around
                // TODO : Code will need to be added to stop the guard from moving while looking around animation is playing.
                context.navAgent.SetDestination(Vector3.zero);
            }

            // Move top most checkpoint to bottom of the queue.
            patrolCheckpoints.Enqueue(patrolCheckpoints.Dequeue());

        }

    }

    public override void TransitionState()
    {

    }

    public override void HandleTransitions()
    {

    }
}
