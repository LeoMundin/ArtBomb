using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Burst.Intrinsics;
using UnityEngine;

public class ObjectiveContainer : MonoBehaviour
{
    //This script will store all of the code for the side objectives which can then be accessed from the ObjectiveManager script
    #region Variables
    ObjectiveManager om;

    float artTotalHealth;
    float camTotalHealth;
    GameObject[] art;
    GameObject[] cams;
    GameObject[] guards;
    
    GameObject[] objTexts;
    [HideInInspector] public TextMeshProUGUI objText1;
    [HideInInspector] public TextMeshProUGUI objText2;
    [HideInInspector] public TextMeshProUGUI objText3;

    bool hasBeenSpotted = false;
    #endregion

    private void Awake()
    {
        om = GetComponent<ObjectiveManager>();

        objTexts = GameObject.FindGameObjectsWithTag("SideObjectiveText");
        objText1 = objTexts[1].GetComponent<TextMeshProUGUI>();
        objText2 = objTexts[2].GetComponent<TextMeshProUGUI>();
        objText3 = objTexts[0].GetComponent<TextMeshProUGUI>();

        //TODO: Change this to be conditional based on if the side objective is present
        art = GameObject.FindGameObjectsWithTag("Art");
        cams = GameObject.FindGameObjectsWithTag("CamEnabled");
        guards = GameObject.FindGameObjectsWithTag("Sentur-E");

    }

    public void objComplete(TextMeshProUGUI text, bool complete)
    {
        text.fontStyle = FontStyles.Strikethrough;
        complete = true;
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
            objComplete(om.vandalSlot, om.vandalComplete);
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
            objComplete(om.killSlot, om.killComplete);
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
                    om.undetectedComplete = false;
                    om.undetectedSlot.color = Color.red;
                }
            }
        }
    }

    #endregion
}
