using Mono.Cecil.Cil;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerGunState : PlayerBaseState
{

    // put variables that need to be accessed from the inspector on the player state manager and store a refernence to that in here

    public override void EnterState(PlayerStateManager manager)
    {

        // Code that that goes on start
        Debug.Log("Gun State");

    }

    public override void UpdateState(PlayerStateManager manager)
    {

        // Code for update

    }
}
