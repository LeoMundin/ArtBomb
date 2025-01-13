using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityInteract : InteractBase
{
    private GameObject[] camfov;
    private void Awake()
    {
        camfov = GameObject.FindGameObjectsWithTag("SecurityCam");
    }

    public override void OnInteract()
    {
        foreach (GameObject cam in camfov)
        {
            cam.GetComponent<SecurityCamHealth>().TakeDamage(1);
        }
    }
}
