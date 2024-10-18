using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityCamScanState : BaseState
{

    public override void EnterState(StateManager manager)
    {

    }

    public override void UpdateState(StateManager manager)
    {

        Debug.Log("Scanning");
        manager.PassTurn();
       
    }

}
