using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardStunState : GuardBaseState
{

    /// <summary>
    /// Constructs this class passing the context to the base constructor.
    /// </summary>
    /// <param name="context"> class containing variables needed by guard states. </param>
    public GuardStunState(GuardStateContext context) : base(context) { }


    #region Variables

    private bool isStunned;
    private GameObject stateEffect;

    #endregion


    public override void EnterState()
    {
        context.musicControler.stopGuardChase();

        context.animatorController.SetStunnedCondition(true);

        stateEffect = GameObject.Instantiate(context.stunEffect, context.guardMeshTransform.position + new Vector3(0, 1f, 0), Quaternion.identity, context.guardMeshTransform);

        // Starts the stun cooldown.
        context.StartCoroutine(StunnedPeriod());


    }

    public override void UpdateState()
    {



        

    }

    public override void TransitionState()
    {
     
    }

    public override void HandleTransitions()
    {

    }


    IEnumerator StunnedPeriod()
    {

        context.navAgent.isStopped = true;
        context.ToggleFOV(false);

        yield return new WaitForSeconds(context.stunDuration);

        context.navAgent.isStopped = false;
        context.ToggleFOV(true);

        
        context.animatorController.SetStunnedCondition(false);

        if (context.detectedTargetTransform.tag != "Player")
        {
            context.detectedTargetTransform = context.transform;
        }

        context.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Search);
    }
}