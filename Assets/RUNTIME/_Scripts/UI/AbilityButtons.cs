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

    public void GunButton()
    {
        pm.SwitchState(pm.gunState);
    }

    public void BombButton()
    {
        pm.SwitchState(pm.bombState);
    }

    public void DisableMovement()
    {
        moveScript.enabled = false;
    }

    public void EnableMovement()
    {
        moveScript.enabled = true;
    }
}
