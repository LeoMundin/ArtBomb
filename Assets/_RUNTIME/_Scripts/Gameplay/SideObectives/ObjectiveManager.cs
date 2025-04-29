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

    [HideInInspector] public TextMeshProUGUI vandalSlot;
    [HideInInspector] public TextMeshProUGUI killSlot;
    [HideInInspector] public TextMeshProUGUI undetectedSlot;

    [HideInInspector] public bool vandalComplete;
    [HideInInspector] public bool killComplete;
    [HideInInspector] public bool undetectedComplete = true;

    string vandalText = "Vandalise every artpiece";
    string killText = "Paint all of the cameras";
    string undetectedText = "Don't get spotted by any guards";
    #endregion

    private void Awake()
    {
        oc = GetComponent<ObjectiveContainer>();
    }


    private void Start()
    {
        //Use switch cases to run correct objectives based on the ID variables
        //Format for adding objectives (ALL OF THIS HAS TO BE DONE OR IT WILL NOT WORK): assign delegate --> assign text --> assign slot on UI

        //SLOT 1
        switch (objective1ID)
        {
            case 0:
                obj1 = oc.VandalAll;
                oc.objText1.text = vandalText;
                vandalSlot = oc.objText1;
                break;
            case 1:
                obj1 = oc.KillCams;
                oc.objText1.text = killText;
                killSlot = oc.objText1;
                break;
            case 2:
                obj1 = oc.BeUndetected;
                oc.objText1.text = undetectedText;
                undetectedSlot = oc.objText1;
                break;
        }

        //SLOT 2
        switch (objective2ID)
        {
            case 0:
                obj2 = oc.VandalAll;
                oc.objText2.text = vandalText;
                vandalSlot = oc.objText2;
                break;
            case 1:
                obj2 = oc.KillCams;
                oc.objText2.text = killText;
                killSlot = oc.objText2;
                break;
            case 2:
                obj2 = oc.BeUndetected;
                oc.objText2.text = undetectedText;
                undetectedSlot = oc.objText2;
                break;
        }

        //SLOT 3
        switch (objective3ID)
        {
            case 0:
                obj3 = oc.VandalAll;
                oc.objText3.text = vandalText;
                vandalSlot = oc.objText3;
                break;
            case 1:
                obj3 = oc.KillCams;
                oc.objText3.text = killText;
                killSlot = oc.objText3;
                break;
            case 2:
                obj3 = oc.BeUndetected;
                oc.objText3.text = undetectedText;
                undetectedSlot = oc.objText3;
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
