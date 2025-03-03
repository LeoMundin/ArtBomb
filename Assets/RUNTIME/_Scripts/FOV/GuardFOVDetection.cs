using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(GuardStateMachine), typeof(GuardStateContext))]
public class GuardFOVDetection : FOVDetection
{

    GuardStateMachine stateMachine;
    GuardStateContext stateContext;

    private void Awake()
    {

        // Store references to the guard's context and state machine for later use.
        stateMachine = GetComponent<GuardStateMachine>();
        stateContext = GetComponent<GuardStateContext>();
    }

    /// <summary>
    /// Sets the guard's fov target to be the decteted object, then initiates the chase state.
    /// </summary>
    /// <param name="detectedGameObject"> The game object which was detected by the fov script. </param>
    public override void OnTargetDetection(GameObject detectedGameObject)
    {

        stateContext.fovTargetTransform = detectedGameObject.transform;

        stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Chase);

    }
}
