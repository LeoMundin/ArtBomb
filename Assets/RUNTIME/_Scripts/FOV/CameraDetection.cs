using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraDetection : FOVDetection
{

    public override void OnTargetDetection(GameObject detectedGameObject)
    {

        Debug.Log(String.Format("{0} has been spotted by {1}", detectedGameObject.name, gameObject.name));

    }
}
