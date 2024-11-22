using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager manager)
    {

        // What to do when this entity is active
        Debug.Log("Idle");
    }

    public override void UpdateState(PlayerStateManager manager)
    {
        // Tells the Locomotion script to run its move function


    }

    public override void ExitState(PlayerStateManager manager)
    {
        Debug.Log("Exit State");
    }
}
