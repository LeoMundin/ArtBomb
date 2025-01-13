using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityInteract : InteractBase
{
    private GameObject[] cameraList;
    private GameObject[] motionList;
    private void Awake()
    {
        cameraList = GameObject.FindGameObjectsWithTag("SecurityCam");
        motionList = GameObject.FindGameObjectsWithTag("MotionSensor");
    }

    public override void OnInteract()
    {
        foreach (GameObject cam in cameraList)
        {
            cam.GetComponent<SecurityCamHealth>().TakeDamage(1);
        }
        foreach (GameObject motion in motionList)
        {
            motion.SetActive(false);
        }
        Destroy(this);
    }
}
