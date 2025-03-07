using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;

public class ObjectiveContainer : MonoBehaviour
{
    //This script will store ALL of the code for the side objectives which can then be accessed from the ObjectiveManager script
    #region Variables

    float artTotalHealth;
    float camTotalHealth;
    GameObject[] art;
    GameObject[] cams;
    GameObject[] guards;

    bool hasBeenSpotted = false;
    #endregion

    private void Awake()
    {
        //TODO: Change this to be conditional based on if the side objective is present
        art = GameObject.FindGameObjectsWithTag("Art");
        cams = GameObject.FindGameObjectsWithTag("CamEnabled");
        guards = GameObject.FindGameObjectsWithTag("Sentur-E");
    }

    #region Objectives

    //This function contains the code for the "Vandalise all artwork" side objective
    public void VandalAll()
    {
        artTotalHealth = 0;

        foreach (GameObject piece in art)
        {
            artTotalHealth += piece.GetComponent<PaintingHealth>().currentHealth;
        }

        if (artTotalHealth <= 0)
        {
            Debug.Log("Side objective complete");
        }
    }

    //Paint over all the cameras in the level
    public void KillCams()
    {
        camTotalHealth = 0;

        foreach (GameObject cam in cams)
        {
            camTotalHealth += cam.GetComponent<SecurityCamHealth>().currentHealth;
        }

        if (camTotalHealth <= 0)
        {
            Debug.Log("Side objective complete");
        }
    }

    //Don't get spotted by the guard
    public void BeUndetected()
    {

        if (!hasBeenSpotted)
        {
            foreach (GameObject guard in guards)
            {
                GuardStateMachine gsm = guard.GetComponentInChildren<GuardStateMachine>();

                if (gsm.currentState.ToString() == "GuardChaseState")
                {
                    hasBeenSpotted = true;
                    //TODO: Fail side objective here
                }
            }
        }
    }

    #endregion
}
