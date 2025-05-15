using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

public class CameraDetection : FOVDetection
{

    #region Global Variables

    [SerializeField] private Transform controlRoomTransform;
    [SerializeField] private GuardStateContext headGuardStateContext;
    [SerializeField] private float headGuardAlertCooldownDuration = 5f;

    private Material fovMaterial;

    private bool onCooldown;

    #endregion

    private void Awake()
    {
        Assert.IsNotNull(headGuardStateContext, String.Format("{0} has not had a Head Guard assigned to it.", gameObject.name));
        Assert.IsNotNull(controlRoomTransform, String.Format("{0} has no Conrol Room Transform assigned to it.", gameObject.name));

        fovMaterial = fovRenderer.GetComponent<MeshRenderer>().material;

        fovMaterial.SetColor("_Base_Colour", fovRenderer.fovConeInactiveColour);
       
    }

    public override void OnTargetDetection(GameObject detectedGameObject)
    {


        fovMaterial.SetColor("_Base_Colour", fovRenderer.fovConeActiveColour);

        AlertHeadGuardToInvestigateCam();


    }


    /// <summary>
    /// Sets the search target of the head guard to be this cameras position, then set them to search the area around the camera.
    /// </summary>
    private void AlertHeadGuardToInvestigateCam()
    {


        if(headGuardStateContext.stateMachine.currentState == headGuardStateContext.stateMachine.States[GuardStateMachine.EGuardStateKey.Patrol] && !onCooldown)
        {
            StartCoroutine(Cooldown());
            AudioManager_.instance.PlayOneShot(FMODEvents.instance.SeenByCamera, transform.position);
            headGuardStateContext.detectedTargetTransform = gameObject.transform;
            headGuardStateContext.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Search);

        }
    }


    /// <summary>
    /// Sets the search target of the head guard to be the control rooms transform, then set them to search the area around the control room.
    /// </summary>
    public void AlertHeadGuardToInvestigateControlRoom()
    {
        if (headGuardStateContext.stateMachine.currentState == headGuardStateContext.stateMachine.States[GuardStateMachine.EGuardStateKey.Patrol])
        {

            headGuardStateContext.detectedTargetTransform = controlRoomTransform;
            headGuardStateContext.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Search);

        }
    }

    /// <summary>
    /// Starts a cooldown delay between each detection of the player.
    /// </summary>
    IEnumerator Cooldown()
    {
        onCooldown = true;
        yield return new WaitForSeconds(headGuardAlertCooldownDuration);
        fovMaterial.SetColor("_Base_Colour", fovRenderer.fovConeInactiveColour);
        onCooldown = false;
    }
}
