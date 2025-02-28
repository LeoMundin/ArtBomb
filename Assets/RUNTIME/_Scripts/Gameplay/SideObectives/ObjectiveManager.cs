using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectiveManager : MonoBehaviour
{
    #region Variables
    ObjectiveContainer oc;

    //These 3 variables will control which side objectives are active in the level. They must be assigned in the inspector because of this.
    [SerializeField] int objective1;
    [SerializeField] int objective2;
    [SerializeField] int objective3;

    #endregion

    private void Awake()
    {
        oc = GetComponent<ObjectiveContainer>();
    }

    private void Update()
    {
        //Use switch case to run correct objectives
        switch (objective1)
        {
            case 0:
                objective1 = 1;
                break;

            case 1:
                oc.VandalAll();
                break;
        }
    }



}
