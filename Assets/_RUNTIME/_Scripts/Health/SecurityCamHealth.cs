using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityCamHealth : Health{

    #region Variables

    [SerializeField] private string CAM_DISABLED_TAG = "CamDisabled";
    [SerializeField] private CameraDetection cameraDetection;
    [SerializeField] private MeshRenderer fovRenderer;

    #endregion

    public override void OnDie()
    {

        DisableCamera();

        // TODO : Add some sort of dead animation.

    }

    /// <summary>
    /// Sets the tag of the camera to "Disabled" and also disables all the cameras fov functionality.
    /// </summary>
    private void DisableCamera()
    {
        gameObject.tag = CAM_DISABLED_TAG;
        cameraDetection.enabled = false;
        fovRenderer.enabled = false;
    }

}
