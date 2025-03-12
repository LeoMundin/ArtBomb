using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

public class CameraDetection : FOVDetection
{

    #region Global Variables

    [SerializeField] private GuardStateContext headGuardStateContext;

    #endregion

    private void Awake()
    {
        Assert.IsNotNull(headGuardStateContext, String.Format("{0} has not had a Head Guard assigned to it.", gameObject.name));
    }

    public override void OnTargetDetection(GameObject detectedGameObject)
    {
        fovRenderer.GetComponent<MeshRenderer>().material.color = new Color(1, 0, 0, 0.5f);

        AlertHeadGuardToInvestigateCam();

        Debug.Log(String.Format("{0} has been spotted by {1}", detectedGameObject.name, gameObject.name));

        fovRenderer.GetComponent<MeshRenderer>().material.color = new Color(0.65f, 0.65f, 0.65f, 0.5f);
    }


    /// <summary>
    /// Sets the search target of the head guard to be this cameras position, then set them to search the area around the camera.
    /// </summary>
    private void AlertHeadGuardToInvestigateCam()
    {

        if(headGuardStateContext.stateMachine.currentState == headGuardStateContext.stateMachine.States[GuardStateMachine.EGuardStateKey.Patrol])
        {
            headGuardStateContext.detectedTargetTransform = gameObject.transform;
            headGuardStateContext.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Search);

        }

    }
}
