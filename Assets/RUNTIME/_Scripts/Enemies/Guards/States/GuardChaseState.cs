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
        context.fovMeshRenderer.enabled = false;

    }

    public override void UpdateState()
    {

        // Move to the detected target.
        context.navAgent.SetDestination(context.detectedTargetTransform.position);

    }

    public override void TransitionState()
    {

        // Re-enable the FOV cone visual.
        context.fovMeshRenderer.enabled = true;

    }

}
