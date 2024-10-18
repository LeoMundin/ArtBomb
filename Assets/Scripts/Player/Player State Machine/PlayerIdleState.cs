using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : BaseState
{
    public override void EnterState(StateManager manager)
    {

        // What to do when this entity is active
        Debug.Log("Idle");
    }

    public override void UpdateState(StateManager manager)
    {
        // Tells the Locomotion script to run its move function


    }
}
