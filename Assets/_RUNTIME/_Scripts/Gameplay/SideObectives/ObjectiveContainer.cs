using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.UI;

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

    [Header("array OF Objective ticks")]
    [SerializeField] private Image TickArt;
    [SerializeField] private Image TickCamera;
    [SerializeField] private Image TickEscape;
    [SerializeField] private Image X_art;
    [SerializeField] private Image X_Camera;
    [SerializeField] private Image X_Escape;

    bool hasBeenSpotted = false;
    #endregion

    private void Awake()
    {
        om = GetComponent<ObjectiveManager>();

     //   objTexts = GameObject.FindGameObjectsWithTag("SideObjectiveText");
      //  objText1 = objTexts[1].GetComponent<TextMeshProUGUI>();
      //  objText2 = objTexts[2].GetComponent<TextMeshProUGUI>();
      //  objText3 = objTexts[0].GetComponent<TextMeshProUGUI>();

        //TODO: Change this to be conditional based on if the side objective is present
        art = GameObject.FindGameObjectsWithTag("Art");
        cams = GameObject.FindGameObjectsWithTag("CamEnabled");
        guards = GameObject.FindGameObjectsWithTag("Sentur-E");

    }

    public void objComplete(TextMeshProUGUI text)
    {
        //text.fontStyle = FontStyles.Strikethrough;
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
            X_art.enabled = false;
            TickArt.enabled = true;
            objComplete(om.vandalSlot);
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
            X_Camera.enabled = false;
            TickCamera.enabled = true;
            objComplete(om.killSlot);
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

                Debug.Log(gsm.name);


                if (gsm.currentState.ToString() == "GuardChaseState")
                {

                    X_Escape.enabled = true;
                    Debug.Log("Failed Objective");
                    hasBeenSpotted = true;
                    // om.undetectedSlot.color = Color.red;
                }
            }
        }

    }

    #endregion
}
