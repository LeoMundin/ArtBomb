using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class MotionSensorAlertState : MotionSensorBaseState
{
    /// <summary>
    /// Constructs this class passing the context to the base constructor.
    /// </summary>
    /// <param name="context"> class containing variables needed by motion sensor states. </param>
    public MotionSensorAlertState(MotionSensorStateContext context) : base(context) { }


    #region Variables

    private bool onCooldown;

    #endregion


    public override void EnterState()
    {

        AlertGuardsInRadius();

        context.detectionAreaMeshRenderer.material.color = context.detectionActiveColour;

    }

    public override void UpdateState() { }
    public override void TransitionState() { }
    public override void HandleTransitions() { }


    /// <summary>
    /// Performs a sphere cast, getting the state context of all guards in a set radius.
    /// Then updates their detected target to the motion sensor origin, setting the guards to search that area
    /// </summary>
    private void AlertGuardsInRadius()
    {

        Collider[] nearbyGuardColliders = Physics.OverlapSphere(context.alertOrigin.position, context.ALERT_RADIUS, context.guardLayer);
        foreach (Collider guard in nearbyGuardColliders)
        {

            // TODO : these 2 lines of code arent great and need a better solution.
            // Gets the parent of the collider which should be the "Mesh" object.
            // Then gets the parent of that object which should be the root "Basic Security Guard". Then gets the state context from that.
            GameObject colliderParent = guard.transform.parent.gameObject;
            GuardStateContext guardContext = colliderParent.transform.parent?.GetComponentInChildren<GuardStateContext>();

            // Set guard to search the motion sensor.
            guardContext.detectedTargetTransform = context.alertOrigin.transform;
            guardContext.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Search);

            Debug.Log("Alert on cooldown");
            context.StartCoroutine(AlertCooldown());

        }

    }


    /// <summary>
    /// Cooldown inbetween being alerted
    /// </summary>
    IEnumerator AlertCooldown()
    {

        yield return new WaitForSeconds(context.ALERT_COOLDOWN_DURATION);

        context.stateMachine.SwitchState(MotionSensorStateMachine.EMotionSensorStateKey.Idle);  

    }





}
