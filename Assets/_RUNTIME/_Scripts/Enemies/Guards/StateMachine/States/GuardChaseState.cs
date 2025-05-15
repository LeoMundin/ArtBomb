using FMOD.Studio;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class GuardChaseState : GuardBaseState
{

    /// <summary>
    /// Constructs this class passing the context to the base constructor.
    /// </summary>
    /// <param name="context"> class containing variables needed by guard states. </param>
    public GuardChaseState(GuardStateContext context) : base(context) { }



    public override void EnterState()
    {

        context.navAgent.isStopped=  false;

        // Update the vision cones colour to reflect its status
        //context.fovMeshRenderer.material.color = context.fovRenderer.fovConeActiveColour;
     
        context.animatorController.SetHostileCondition(true);

        context.musicControler.playGuardChase();

    }


    public override void UpdateState()
    {

        HandleTransitions();

        // Move to the detected target.
        context.navAgent.SetDestination(context.detectedTargetTransform.position);

    }

    public override void TransitionState()
    {
        Debug.Log("exit chase");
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
            Debug.Log("Switching to search");
            context.musicControler.stopGuardChase();
            context.animatorController.SetHostileCondition(false);
            context.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Search);
            //context.fovMeshRenderer.material.color = context.fovRenderer.fovConeInactiveColour;
            
        }
        // if target enters attack range, attack them.
        else if(distanceFromChaseTarget <= context.ATTACK_RANGE)
        {

            context.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Attack);

        }

    }
}
