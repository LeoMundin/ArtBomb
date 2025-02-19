using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityInteract : InteractBase
{
    private GameObject[] cameraList;
    private GameObject[] motionList;
    [Range(0,30)]
    [SerializeField] private float seconds = 15f;

    private void Awake()
    {
        cameraList = GameObject.FindGameObjectsWithTag("SecurityCam");
        motionList = GameObject.FindGameObjectsWithTag("MotionSensor");
    }

    public override void OnInteract()
    {
        GetComponent<MeshCollider>().enabled = false;

        foreach (GameObject cam in cameraList)
        {
            cam.transform.Find("FOV Visualization").gameObject.SetActive(false);
            cam.GetComponent<FOVDetection>().enabled=false;
            StartCoroutine(timer());
            Debug.Log("off");
        }
        foreach (GameObject motion in motionList)
        {
            motion.SetActive(false);
        }
        
    }
    IEnumerator timer() 
    {
        yield return new WaitForSeconds(seconds);
        Debug.Log(seconds);
        foreach (GameObject cam in cameraList)
        {
            cam.transform.Find("FOV Visualization").gameObject.SetActive(true);
            cam.GetComponent<FOVDetection>().enabled = true;
        }
        foreach (GameObject motion in motionList)
        {
            motion.SetActive(true);
        }
        GetComponent<MeshCollider>().enabled = true;
        Debug.Log("on");
    }
 
}
