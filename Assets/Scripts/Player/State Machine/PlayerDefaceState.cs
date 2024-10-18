using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Windows;

public class PlayerDefaceState : BaseState
{



    public override void EnterState(StateManager manager)
    {
        // What to do when this entity is active
        Debug.Log("Spray can");
    }

    public override void UpdateState(StateManager manager)
    {

        

            Cursor.lockState = CursorLockMode.Confined;

        // Tells the Locomotion script to run its move function
        PlayerStateManager.instance.def

        // Debug.Log(SecurityCamStateManager.securityCamStateManager._rattleCanRange);
    }

}
