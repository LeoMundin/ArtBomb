using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;

public class ObjectiveContainer : MonoBehaviour
{
    //This script will store ALL of the code for the side objectives which can then be accessed from the ObjectiveManager script
    #region Variables

    float artTotalHealth;
    GameObject[] art;

    #endregion

    private void Awake()
    {
        //Change this to be conditional based on if the side objective is present
        art = GameObject.FindGameObjectsWithTag("Art");
    }

    #region Objectives

    //This function contains the code for the "Vandalise all artwork" side objective
    public void VandalAll()
    {
        artTotalHealth = 0;

        foreach (GameObject piece in art)
        {
            artTotalHealth += piece.GetComponent<PaintingHealth>().currentHealth;
            Debug.Log(artTotalHealth);
        }

        if (artTotalHealth <= 0)
        {
            Debug.Log("Side objective complete");
        }
    }

    #endregion
}
