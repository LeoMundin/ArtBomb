using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityInteract : MonoBehaviour
{
    CameraMaster camfov;
    private void Start()
    {
        camfov = FindFirstObjectByType<CameraMaster>();
    }
    public void Interact()
    {
        for (int i = 0; i < camfov.Cameras.Length;)
        {
            Debug.Log("start");
            camfov.Cameras[i].enabled = false;
            i++;
            Debug.Log("up");
        }

    }
}
