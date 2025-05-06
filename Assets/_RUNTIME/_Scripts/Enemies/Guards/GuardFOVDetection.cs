using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(GuardStateMachine), typeof(GuardStateContext))]
public class GuardFOVDetection : FOVDetection
{

    #region Variables

    private GuardStateMachine stateMachine;
    private GuardStateContext stateContext;
    bool onCooldown = false;

    #endregion

    private void Awake()
    {
        stateMachine = GetComponent<GuardStateMachine>();
        stateContext = GetComponent<GuardStateContext>();
    }


    public override void OnTargetDetection(GameObject detectedGameObject)
    {

        stateContext.detectedTargetTransform = detectedGameObject.transform;

        HandleStateTransitions(detectedGameObject.tag);

    }


    /// <summary>
    /// Checks the tag of the detected object, transitioning to different states based off of the tag and other conditions.
    /// </summary>
    /// <param name="detectedGameObjectTag"></param>
    private void HandleStateTransitions(String detectedGameObjectTag)
    {

        switch (detectedGameObjectTag)
        {
            // If the player is in chase range, chase the player. Otherwise search the detected position.
            case "Player":
                StartCoroutine(playSound());
                HandlePlayerTransitions();
                break;


            // When a defaced painting is spotted, search that paintings area.
            case "DefacedPainting":
                Debug.Log("Spotted Defaced painting");
                stateContext.animatorController.SetHostileCondition(false);
                stateContext.animatorController.SetAttackingCondition(false);
                stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Search);
                break;


            // if a broken camera is found, investigate the control room.
            case "CamDisabled":
                stateContext.animatorController.SetHostileCondition(false);
                stateContext.animatorController.SetAttackingCondition(false);
                stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.InvestigateCam);
                break;

        }
    }


    private void HandlePlayerTransitions()
    {
        float distanceFromPlayer = Vector3.Distance(stateContext.guardMeshTransform.position, stateContext.detectedTargetTransform.position);
        if (distanceFromPlayer <= stateContext.CHASE_RANGE)
        {
            stateContext.animatorController.SetHostileCondition(true);
            stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Chase);
        }
        else
        {
            stateContext.animatorController.SetHostileCondition(false);
            stateContext.animatorController.SetAttackingCondition(false);
            stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Search);
        }
    }

    private IEnumerator playSound()
    {
 
        if(onCooldown == false)
        {
            AudioManager_.instance.PlayOneShot(FMODEvents.instance.SeenByRobot, transform.position);
            onCooldown = true;
            yield return new WaitForSeconds(2);
            onCooldown = false;
        }
        

    }
}
