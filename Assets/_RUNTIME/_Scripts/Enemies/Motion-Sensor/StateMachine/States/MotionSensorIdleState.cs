using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MotionSensorIdleState : MotionSensorBaseState
{
    /// <summary>
    /// Constructs this class passing the context to the base constructor.
    /// </summary>
    /// <param name="context"> class containing variables needed by motion sensor states. </param>
    public MotionSensorIdleState(MotionSensorStateContext context) : base(context) { }


    public override void EnterState()
    {

        // Do nothing, just wait for a change in the enviroment.
        Debug.Log("Idling");

        context.detectionAreaMeshRenderer.material.color = context.detectionInactiveColour;

    }

    public override void UpdateState() { }
    public override void TransitionState() { }
    public override void HandleTransitions() { }


}
