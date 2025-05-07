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
    private float gravity = 9.8f;
    private float shotDistance;
    private float shotAngleRadians = -45f * Mathf.Rad2Deg;
    private float minForce = 0f;
    private float maxForce = 100f;
    private float shotForce = -1f;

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

            pm.projection.SimulateTrajectory(pm._ballPrefab, pm._ballSpawn.position, pm._ballSpawn.forward * shotForce);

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


        // Takes in input, then calculates distance between player and the target location.
        Vector3 mousePositionOnScreen = pm.input.Player.Cursor.ReadValue<Vector2>();
        RaycastHit hit;
        if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePositionOnScreen), out hit, Mathf.Infinity, ~pm._nonNavigableLayer))
        {

            Vector3 targetPosition = new Vector3(hit.point.x, pm._barrelPivot.position.y, hit.point.z);

            // Clamped distance, between player and target, to avoid NaN errors.
            shotDistance = Vector3.Distance(pm._barrelPivot.position, targetPosition);

        }



        // Avoid division by zero or sin(0)
        float sin2Theta = Mathf.Sin(2 * shotAngleRadians);
        if (Mathf.Abs(sin2Theta) < 0.001f) sin2Theta = 0.001f;

        // Calculate shot force bassed on distance to target
        float requiredForce = Mathf.Sqrt((shotDistance * gravity) / sin2Theta);


        float clampedForce = Mathf.Clamp(requiredForce, minForce, maxForce);
        Debug.Log(requiredForce);
        // Update force.
        shotForce = clampedForce;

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
