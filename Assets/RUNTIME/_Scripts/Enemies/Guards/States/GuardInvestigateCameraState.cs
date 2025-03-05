using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.AI;

public class GuardInvestigateCameraState : GuardBaseState
{

    /// <summary>
    /// Constructs this class passing the context to the base constructor.
    /// </summary>
    /// <param name="context"> class containing variables needed by guard states. </param>
    public GuardInvestigateCameraState(GuardStateContext context) : base(context) { }


    #region Variables

    private const float MIN_DISTANCE_FROM_SEARCH_TARGET = 2f;

    #endregion

    public override void EnterState()
    {

        Debug.Log("Investigating");
        // Sets the fov target to be the control room then searches that point
        context.fovTargetTransform = context.controlRoomTransform;
        context.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Search);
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


}
