using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AbilityButtons : MonoBehaviour
{
    PlayerStateManager pm;
    PlayerMovement moveScript;

    private void Awake()
    {
        pm = FindFirstObjectByType<PlayerStateManager>();
        moveScript = FindFirstObjectByType<PlayerMovement>();
    }
    public void SprayButton()
    {
        pm.SwitchState(pm.defaceState);
    }

    //These functions are called by the ability buttons on the UI
    public void GunButton()
    {
        pm.SwitchState(pm.gunState);
    }

    public void BombButton()
    {
        pm.SwitchState(pm.bombState);
    }

    //These functions are called on hover over the ability buttons
    public void DisableMovement()
    {
        moveScript.enabled = false;
    }

    public void EnableMovement()
    {
        moveScript.enabled = true;
    }
}
