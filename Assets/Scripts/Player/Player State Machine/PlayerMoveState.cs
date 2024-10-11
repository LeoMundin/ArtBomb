using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerMoveState : Player_BaseState
{

    public override void StartState(PlayerStateManager manager)
    {
        // What to do when this entity is active
        Debug.Log("Spray can");
    }

    public override void UpdateState(PlayerStateManager manager)
    {
        // Tells the Locomotion script to run its move function
        manager.GetComponent<PlayerLocomotion>().OnMove(); 

    }
}
