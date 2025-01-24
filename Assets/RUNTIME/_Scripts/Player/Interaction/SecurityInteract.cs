using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityInteract : InteractBase
{
    private GameObject[] cameraList;
    private GameObject[] motionList;
    [Range(0,15)]
    [SerializeField] public float seconds;

    private void Awake()
    {
        cameraList = GameObject.FindGameObjectsWithTag("SecurityCam");
        motionList = GameObject.FindGameObjectsWithTag("MotionSensor");
        StartCoroutine(timer());
    }

    public override void OnInteract()
    {
        foreach (GameObject cam in cameraList)
        {
            cam.transform.Find("FOV Visualization").gameObject.SetActive(false);
            cam.GetComponent<FieldOfView>().enabled=false;
            StartCoroutine(timer());
            Debug.Log("off");
        }
        foreach (GameObject motion in motionList)
        {
            motion.SetActive(false);
        }
        //Destroy(this);
        
    }
    IEnumerator timer() 
    {
        yield return new WaitForSeconds(seconds);
        foreach (GameObject cam in cameraList)
        {
            cam.transform.Find("FOV Visualization").gameObject.SetActive(true);
            cam.GetComponent<FieldOfView>().enabled = true;
        }
        foreach (GameObject motion in motionList)
        {
            motion.SetActive(false);
        }
        Debug.Log("on");
    }
 
}
