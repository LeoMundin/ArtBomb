using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerMoveState : BaseState
{

    public override void EnterState(StateManager manager)
    {
        // What to do when this entity is active
        //Debug.Log("Move");
    }

    public override void UpdateState(StateManager manager)
    {
        // Tells the Locomotion script to run its move function
        manager.GetComponent<PlayerLocomotion>().OnMove(); 

    }
}
