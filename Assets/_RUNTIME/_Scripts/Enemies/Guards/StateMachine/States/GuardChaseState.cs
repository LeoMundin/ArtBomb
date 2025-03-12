using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardChaseState : GuardBaseState
{

    /// <summary>
    /// Constructs this class passing the context to the base constructor.
    /// </summary>
    /// <param name="context"> class containing variables needed by guard states. </param>
    public GuardChaseState(GuardStateContext context) : base(context) { }


    public override void EnterState()
    {

        // Disable the FOV cone visual.
        //context.ToggleFOV(false);
        context.fovMeshRenderer.material.color = new Color(1, 0, 0, 0.5f);
    }

    public override void UpdateState()
    {

        HandleTransitions();

        // Move to the detected target.
        context.navAgent.SetDestination(context.detectedTargetTransform.position);

    }

    public override void TransitionState()
    {

        // Re-enable the FOV cone visual.
        //context.ToggleFOV(true);
        
    }


    /// <summary>
    /// Handles the condtions under which the guard will change states.
    /// </summary>
    public override void HandleTransitions()
    {

        // When target leaves chase range, search their position.
        float distanceFromChaseTarget = Vector3.Distance(context.detectedTargetTransform.position, context.guardMeshTransform.position);
        if (distanceFromChaseTarget > context.CHASE_RANGE)
        {

            context.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Search);
            context.fovMeshRenderer.material.color = new Color(0.65f, 0.65f, 0.65f, 0.5f);
        }
        // if target enters attack range, attack them.
        else if(distanceFromChaseTarget <= context.ATTACK_RANGE)
        {

            context.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Attack);

        }

    }
}
