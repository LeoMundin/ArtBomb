using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;

public class PlayerBombState : PlayerBaseState
{

    #region Variables

    private PlayerStateManager pm;
    private float _timer_cooldown = 1f;
    private float cooldownLength = 0f;
    private float shotDistance;
    private bool onCooldown = false;
    private Animator _animator;


    #endregion


    public override void EnterState(PlayerStateManager manager)
    {

        // Saves a reference to the player state manager
        pm = manager;
        cooldownLength = _timer_cooldown;
        pm.projection.line.enabled = true;
        pm._bombAmmoTextUI.enabled = true;
        pm._bombAmmoTextUI.text = pm._bombAmmo.ToString();

        pm.animatorController.SetBombEquippedCondition(true);

    }

    public override void UpdateState(PlayerStateManager manager)
    {
        pm._bombImage.enabled = true;   
        Vector3 cursorPos = Input.mousePosition;
        pm._bombImage.transform.position = new Vector2 (cursorPos.x+30, cursorPos.y-28);

        HandleCooldown();

        if (pm != null) 
        {

            HandleInput();

            // Simulates the barrel to make sure the trajectory visualisation is correct
            pm.projection.SimulateTrajectory(pm._ballPrefab, pm._ballSpawn.position, pm._ballSpawn.forward * pm._force);

        }

    }

    public override void ExitState(PlayerStateManager manager)
    {

        pm.animatorController.SetBombEquippedCondition(false);

        pm.projection.line.positionCount = 0;
        pm.projection.line.enabled = false;
        pm._bombAmmoTextUI.enabled = false;
        pm._bombImage.enabled=false;    

    }

    private void HandleCooldown()
    {

        if (onCooldown)
        {

            cooldownLength -= Time.deltaTime;

            if (cooldownLength <= 0)
            {

                cooldownLength = _timer_cooldown;
                onCooldown = false;

            }

        }

    }

    private void HandleInput()
    {

        #region Aim calculation

        double shotAngle;

        // Takes in input, then calculates distance between player and the target location.
        RaycastHit hit;
        Vector3 mousePositionInWorld = pm.input.Player.Cursor.ReadValue<Vector2>();
        if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePositionInWorld), out hit, Mathf.Infinity, ~pm._nonNavigableLayer))
        {

            Vector3 targetPosition = new Vector3(hit.point.x, pm._barrelPivot.position.y, hit.point.z);

            // Clamped distance, between player and target, to avoid NaN errors.
            shotDistance = Mathf.Clamp(Vector3.Distance(pm._barrelPivot.position, targetPosition), 0, 10);

        }

        // Angle calculation.
        float gravity = -9.8f;
        shotAngle = 0.5 * Mathf.Asin((gravity * shotDistance) / Mathf.Pow(pm._force, 2));

        // Update barrel angle.
        pm._barrelPivot.localRotation = Quaternion.Euler((float)(shotAngle * Mathf.Rad2Deg), 0, 0);

        #endregion


        if (pm.input.Player.Fire.WasReleasedThisFrame() && !onCooldown && pm._bombAmmo > 0)
        {

            pm.animatorController.TriggerThrow();

            onCooldown = true;
            OnFire();
        }

    }

    private void OnFire() 
    {

        // Spawn bomb and add force along trajectory line
        var bombObject = Object.Instantiate(pm._ballPrefab, pm._ballSpawn.position, pm._ballSpawn.rotation);
        bombObject.GetComponent<Bomb>().Init(pm._ballSpawn.forward * pm._force, false);

        // Update ammo count and UI
        pm._bombAmmo -= 1;
        pm._bombAmmoTextUI.text = pm._bombAmmo.ToString();

        // TODO : Add launch particles

    }
}
