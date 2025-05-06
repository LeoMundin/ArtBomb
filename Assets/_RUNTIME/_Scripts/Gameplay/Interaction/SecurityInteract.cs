using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SecurityInteract : InteractBase
{
    #region Variables
    [SerializeField] private string CAM_DISABLED_TAG = "CamDisabled";
    [SerializeField] private string CAM_ENABLED_TAG = "CamEnabled";
    [SerializeField] private string MOTION_SENSOR_TAG = "MotionSensor";

    private GameObject[] cameraList;
    private GameObject[] motionList;
    [Range(0,60)]
    [SerializeField] private float seconds = 15f;
    [SerializeField] private TextMeshPro timerText;

    [SerializeField] private GameObject disableEffect;

    //secondsValue is the value used in the timer
    private float secondsValue;
    #endregion

    private void Awake()
    {
        cameraList = GameObject.FindGameObjectsWithTag(CAM_ENABLED_TAG);
        motionList = GameObject.FindGameObjectsWithTag(MOTION_SENSOR_TAG);
        timerText = GetComponentsInChildren<TextMeshPro>()[1];
    }

    private void Update()
    {
        //Displays a countdown timer with the value "seconds"
        if (timerText.enabled == true && secondsValue > 0)
        {
            secondsValue -= Time.deltaTime;
            timerText.text = Mathf.Round(secondsValue).ToString();
        }
        else if (timerText.enabled == true)
        {
            timerText.enabled = false;
        }
    }

    public override void OnInteract()
    {
        //Disabling mesh collider prevents repeat interactions
        GetComponent<MeshCollider>().enabled = false;
        GetComponentInChildren<SpriteRenderer>().enabled = true;

        //Disables all cameras and motion sensors
        foreach (GameObject cam in cameraList)
        {
            GameObject stunEffect = GameObject.Instantiate(disableEffect, cam.transform.position + new Vector3(-0.1f, 2f, -0.2f), Quaternion.identity, cam.transform);
            cam.transform.Find("FOV Visualization").gameObject.SetActive(false);
            cam.GetComponent<CameraDetection>().enabled = false;
            cam.tag = CAM_DISABLED_TAG;
            StartCoroutine(timer(stunEffect));
            AudioManager_.instance.PlayOneShot(FMODEvents.instance.ButtonClick, gameObject.transform.position);
        }
        foreach (GameObject motion in motionList)
        {
            motion.SetActive(false);
        }
        secondsValue = seconds;
        timerText.enabled = true;
    }

    //Waits "seconds" amount of time and then renables all cameras and motion sensors
    IEnumerator timer(GameObject effect) 
    {
        yield return new WaitForSeconds(seconds);
        Debug.Log(seconds);
        foreach (GameObject cam in cameraList)
        {
            cam.transform.Find("FOV Visualization").gameObject.SetActive(true);
            cam.GetComponent<FOVDetection>().enabled = true;
            cam.tag = CAM_ENABLED_TAG;
            cam.GetComponent<CameraDetection>().AlertHeadGuardToInvestigateControlRoom();
            GameObject.Destroy(effect);
        }
        foreach (GameObject motion in motionList)
        {
            motion.SetActive(true);
        }
        GetComponent<MeshCollider>().enabled = true;
        GetComponentInChildren<SpriteRenderer>().enabled = false;
    }
 
}
