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

        // Sets the detected transform to be the target of all the detection behaviour for the guard.
        stateContext.fovTargetTransform = detectedGameObject.transform;

        stateContext.fovTargetLayerMask = detectedGameObject.layer;

        HandleStateTransitions(detectedGameObject);

    }

    /// <summary>
    /// Checks the tag of the detected object, transitioning to different states based off of the tag and other conditions.
    /// </summary>
    /// <param name="detectedGameObject"></param>
    private void HandleStateTransitions(GameObject detectedGameObject)
    {

        string detectedTag = detectedGameObject.tag;
        
        switch (detectedTag)
        {
            case "Player":

                // If the player is in chase range, chase the player. Otherwise search the detected position.
                float distanceFromPlayer = Vector3.Distance(stateContext.meshTransform.position, detectedGameObject.transform.position);
                if(distanceFromPlayer <= stateContext.CHASE_RANGE)
                {
                    stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Chase);

                }else
                {
                    stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Search);
                }

                break;

            case "DefacedPainting":

                stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Search);

                break;

            case "CamDisabled":

                stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.InvestigateCam);
                break;


            // Cases for other object tags here...
        }
    }

}
