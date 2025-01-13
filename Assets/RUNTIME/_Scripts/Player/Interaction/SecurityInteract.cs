using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityInteract : MonoBehaviour
{
    private GameObject[] camfov;
    private void Awake()
    {
        camfov = GameObject.FindGameObjectsWithTag("SecurityCam");
    }
    public void Interact()
    {
        foreach (GameObject cam in camfov)
        {
            cam.GetComponent<SecurityCamHealth>().TakeDamage(1);
        }
    }
}
