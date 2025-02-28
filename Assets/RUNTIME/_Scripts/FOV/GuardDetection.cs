using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(GuardStateMachine), typeof(GuardStateContext))]
public class GuardDetection : FOVDetection
{

    GuardStateMachine stateMachine;
    GuardStateContext stateContext;

    private void Awake()
    {
        stateMachine = GetComponent<GuardStateMachine>();
        stateContext = GetComponent<GuardStateContext>();
    }

    public override void OnTargetDetection(Transform target)
    {

        // Pass the target to the guards context, then starts chasing.
        stateContext.detectedTargetTransform = target;
        stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Chase);

        Debug.Log(String.Format("{0} has been spotted by {1}", target.name, gameObject.name));

    }
}
