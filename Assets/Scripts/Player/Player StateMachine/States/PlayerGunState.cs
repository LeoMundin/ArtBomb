using Mono.Cecil.Cil;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerGunState : PlayerBaseState
{

    // put variables that need to be accessed from the inspector on the player state manager and store a reference to that in here
    private PlayerStateManager pm;


    public override void EnterState(PlayerStateManager manager)
    {

        // Code that that goes on start
        Debug.Log("Gun State");
        pm = manager;

    }

    public override void UpdateState(PlayerStateManager manager)
    {
        // Code for update
        Vector2 mousePos = pm.input.Player.Cursor.ReadValue<Vector2>();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        Debug.DrawRay(pm._playerTransform.position, ray.direction, Color.red);
    }
}
