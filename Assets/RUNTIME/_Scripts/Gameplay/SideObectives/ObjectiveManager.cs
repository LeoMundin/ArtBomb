using System;
using System.Collections;
using System.Collections.Generic;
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
    #endregion

    private void Awake()
    {
        oc = GetComponent<ObjectiveContainer>();
    }

    private void Start()
    {
        //Use switch cases to run correct objectives
        switch (objective1ID)
        {
            case 0:
                obj1 = oc.VandalAll;
                break;
            case 1:
                obj1 = oc.KillCams;
                break;
            case 2:
                obj1 = oc.BeUndetected;
                break;
        }

        switch (objective2ID)
        {
            case 0:
                obj2 = oc.VandalAll;
                break;
            case 1:
                obj2 = oc.KillCams;
                break;
            case 2:
                obj2 = oc.BeUndetected;
                break;
        }

        switch (objective3ID)
        {
            case 0:
                obj3 = oc.VandalAll;
                break;
            case 1:
                obj3 = oc.KillCams;
                break;
            case 2:
                obj3 = oc.BeUndetected;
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
