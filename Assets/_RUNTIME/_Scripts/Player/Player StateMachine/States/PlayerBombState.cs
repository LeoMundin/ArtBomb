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
    private bool onCooldown = false;
    private Animator _animator;

    // Shot calculation
    private float GRAVITY = 9.8f;
    private float THROW_ANGLE_RADIANS;
    private float MIN_FORCE = 0f;
    private float MAX_FORCE = 10f;
    private float throwDistanceToTarget;
    private float throwForce = 0f;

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

        MAX_FORCE = pm.THROW_MAX_FORCE;

        THROW_ANGLE_RADIANS = pm.THROW_ANGLE_DEGREES * Mathf.Rad2Deg;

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
            pm.projection.SimulateTrajectory(pm._ballPrefab, pm._ballSpawn.position, pm._ballSpawn.forward * throwForce);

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

        CalculateThrowForce();


        if (pm.input.Player.Fire.WasReleasedThisFrame() && !onCooldown && pm._bombAmmo > 0)
        {

            pm.animatorController.TriggerThrow();

            onCooldown = true;
            OnFire();
        }

    }


    /// <summary>
    /// Gets the mouse position in the world, calculates the distance to that point in the world and adjusts the throw force to apply enough force to hit that point.
    /// </summary>
    private void CalculateThrowForce()
    {

        // Calculate distance from the mouse position in the world, to the player.
        Vector3 mousePositionOnScreen = pm.input.Player.Cursor.ReadValue<Vector2>();
        RaycastHit hit;
        if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePositionOnScreen), out hit, Mathf.Infinity, ~pm._nonNavigableLayer))
        {

            //Position of the throw target, on the same y axis as the bomb origin.
            Vector3 targetPosition = new Vector3(hit.point.x, pm._barrelPivot.position.y, hit.point.z);

            throwDistanceToTarget = Vector3.Distance(pm._barrelPivot.position, targetPosition);

        }

        // Avoid division by zero or sin(0)
        float sin2Theta = Mathf.Sin(2 * THROW_ANGLE_RADIANS);
        if (Mathf.Abs(sin2Theta) < 0.001f) sin2Theta = 0.001f;

        // Calculate force reqired to hit target and clamp it to limit the values within a specified range
        float requiredForce = Mathf.Sqrt((throwDistanceToTarget * GRAVITY) / sin2Theta);
        float clampedForce = Mathf.Clamp(requiredForce, MIN_FORCE, MAX_FORCE);

        throwForce = clampedForce;

    }

    private void OnFire() 
    {

        // Spawn bomb and add force along trajectory line
        var bombObject = Object.Instantiate(pm._ballPrefab, pm._ballSpawn.position, pm._ballSpawn.rotation);
        bombObject.GetComponent<Bomb>().Init(pm._ballSpawn.forward * throwForce, false);

        // Update ammo count and UI
        pm._bombAmmo -= 1;
        pm._bombAmmoTextUI.text = pm._bombAmmo.ToString();

        // TODO : Add launch particles

    }
}
