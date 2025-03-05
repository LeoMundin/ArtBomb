using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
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

        // Sets the detected transform to be the target of all the detection behaviour for the guard.
        stateContext.fovTargetTransform = detectedGameObject.transform;
        stateContext.fovTargetLayerMask = detectedGameObject.layer;

        Debug.Log("Something was detected");

        HandleStateTransitions(detectedGameObject);

    }


    /// <summary>
    /// Checks the tag of the detected object, transitioning to different states based off of the tag and other conditions.
    /// </summary>
    /// <param name="detectedGameObject"></param>
    private void HandleStateTransitions(GameObject detectedGameObject)
    {

        string detectedTag = detectedGameObject.tag;
        Debug.Log(detectedTag);
        switch (detectedTag)
        {
            // If the player is in chase range, chase the player. Otherwise search the detected position.
            case "Player":

                float distanceFromPlayer = Vector3.Distance(stateContext.meshTransform.position, detectedGameObject.transform.position);
                if(distanceFromPlayer <= stateContext.CHASE_RANGE)
                {
                    stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Chase);

                }else
                {
                    stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Search);
                }

                break;

            // When a defaced painting is spotted, search that paintings area.
            case "DefacedPainting":

                stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Search);

                break;

            // if a broken camera is found, investigate the control room.
            case "CamDisabled":

                stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.InvestigateCam);
                break;

        }
    }

}
