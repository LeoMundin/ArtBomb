using System;
using UnityEngine;


public class FOVDetection : MonoBehaviour
{
    #region Variables

    [Tooltip("The layers which will trigger detection.")]
    [SerializeField] private LayerMask detectableLayerMask;

    [SerializeField] protected FOVRenderer fovRenderer;

    #endregion

    private void FixedUpdate()
    {
        CheckFOVCone();
    }


    /// <summary>
    /// Performs a sphere cast, filerting out the detectable colliders then filters through all of the detected colliders,
    /// to see if they are in the detection area and not obscured by a wall.
    /// </summary>
    private void CheckFOVCone()
    {

        Collider[] radiusCollisonCheck = Physics.OverlapSphere(fovRenderer.transform.position, fovRenderer.coneRadius, detectableLayerMask);
        if (radiusCollisonCheck.Length != 0)
        {
            foreach (Collider collider in radiusCollisonCheck)
            {

                Transform targetTransform = collider.transform;
                Debug.Log(targetTransform.gameObject.name);
                Vector3 directionToTarget = (targetTransform.position - fovRenderer.transform.position);


                // Check if the target is within the FOV angle and that there are no obstacles blocking view.
                if (Vector3.Angle(fovRenderer.transform.forward, directionToTarget) < fovRenderer.coneAngle / 2 &&
                    !Physics.Raycast(fovRenderer.transform.position, directionToTarget, fovRenderer.coneRadius, fovRenderer.obstacleLayer))
                {

                    OnTargetDetection(targetTransform.gameObject);

                }
            }
        }
    }


    /// <summary>
    /// The base function for any code that needs to be performed when a detectable object falls into the FOV cone area.
    /// </summary>
    /// <param name="detectedGameObject">Refernce to the GameObject which was detected.</param>
    public virtual void OnTargetDetection(GameObject detectedGameObject)
    {

        Debug.Log(String.Format("{0} has been spotted", detectedGameObject.name));

    }

}
