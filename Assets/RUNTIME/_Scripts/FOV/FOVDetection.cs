using NUnit.Framework.Constraints;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class FOVDetection : MonoBehaviour
{
    #region Variables

    public FOVRenderer fovRenderer;

    // Layer masks to determine what is considered a target and what can obstruct the view
    [Tooltip("target mask is put on the player allowing the fov to find the player/target")]
    [SerializeField] private LayerMask targetLayerMask;

    #endregion

    private void FixedUpdate()
    {
        CheckFOVCone();
    }

    /// <summary>
    /// Detects if the player is in the field of view and calculates the distance to the player.
    /// If the player is detected, it updates the visibility state.
    /// </summary>
    private void CheckFOVCone()
    {

        Collider[] radiusCollisonCheck = Physics.OverlapSphere(fovRenderer.transform.position, fovRenderer.coneRadius, targetLayerMask);
        if (radiusCollisonCheck.Length != 0)
        {

            Transform targetTransform = radiusCollisonCheck[0].transform;
            Vector3 directionToTarget = (targetTransform.position - transform.position).normalized;
            float distanceToTarget = Vector3.Distance(transform.position, targetTransform.position);

            // Check if the target is within the FOV angle and that there are no obstacles blocking view.
            if (Vector3.Angle(fovRenderer.transform.forward, directionToTarget) < fovRenderer.coneAngle / 2 &&
                !Physics.Raycast(fovRenderer.transform.position, directionToTarget, distanceToTarget, fovRenderer.obstacleLayer)){

                OnTargetDetection(targetTransform.gameObject);

            }
            
        }
       
    }

    public virtual void OnTargetDetection(GameObject detectedGameObject)
    {

        Debug.Log(String.Format("{0} has been spotted", detectedGameObject.name));

    }

}
