using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMaster : MonoBehaviour
{
    public FieldOfView[] Cameras;

    private void Start()
    {
        Cameras = GetComponentsInChildren<FieldOfView>();
    }
}
