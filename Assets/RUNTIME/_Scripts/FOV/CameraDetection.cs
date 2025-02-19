using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraDetection : FOVDetection
{

    public override void OnTargetDetection(Transform target)
    {

        Debug.Log(String.Format("{0} has been spotted by {1}", target.name, gameObject.name));

    }
}
