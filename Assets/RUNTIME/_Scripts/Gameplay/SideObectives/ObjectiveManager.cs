using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ObjectiveManager : MonoBehaviour
{
    #region Variables
    ObjectiveContainer oc;

    //These 3 variables will control which side objectives are active in the level. They must be assigned in the inspector because of this.
    [SerializeField] int objective1ID;
    [SerializeField] int objective2ID;
    [SerializeField] int objective3ID;

    private delegate void Obj1Delegate();
    Obj1Delegate obj1;
    private delegate void Obj2Delegate();
    Obj2Delegate obj2;
    private delegate void Obj3Delegate();
    Obj3Delegate obj3;

    public GameObject[] objTexts;

    string vandalText = "Vandalise every artpiece";
    string killText = "Paint all of the cameras";
    string undetectedText = "Don't get spotted by any guards";
    #endregion

    private void Awake()
    {
        oc = GetComponent<ObjectiveContainer>();
        objTexts = GameObject.FindGameObjectsWithTag("SideObjectiveText");
    }

    private void Start()
    {
        //Use switch cases to run correct objectives
        switch (objective1ID)
        {
            case 0:
                obj1 = oc.VandalAll;

                objTexts[2].GetComponent<TextMeshProUGUI>().text = vandalText;
                break;
            case 1:
                obj1 = oc.KillCams;
                objTexts[2].GetComponent<TextMeshProUGUI>().text = killText;
                break;
            case 2:
                obj1 = oc.BeUndetected;
                objTexts[2].GetComponent<TextMeshProUGUI>().text = undetectedText;
                break;
        }

        switch (objective2ID)
        {
            case 0:
                obj2 = oc.VandalAll;
                objTexts[1].GetComponent<TextMeshProUGUI>().text = vandalText;
                break;
            case 1:
                obj2 = oc.KillCams;
                objTexts[1].GetComponent<TextMeshProUGUI>().text = killText;
                break;
            case 2:
                obj2 = oc.BeUndetected;
                objTexts[1].GetComponent<TextMeshProUGUI>().text = undetectedText;
                break;
        }

        switch (objective3ID)
        {
            case 0:
                obj3 = oc.VandalAll;
                objTexts[0].GetComponent<TextMeshProUGUI>().text = vandalText;
                break;
            case 1:
                obj3 = oc.KillCams;
                objTexts[0].GetComponent<TextMeshProUGUI>().text = killText;
                break;
            case 2:
                obj3 = oc.BeUndetected;
                objTexts[0].GetComponent<TextMeshProUGUI>().text = undetectedText;
                break;
        }
    }

    private void Update()
    {
        obj1();
        obj2();
        obj3();
    }



}
