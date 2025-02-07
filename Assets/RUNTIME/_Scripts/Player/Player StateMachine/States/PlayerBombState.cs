using System.Collections;
using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.AI;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;

public class PlayerBombState : PlayerBaseState
{

    #region Variables

    private PlayerStateManager playerManager;
    private float _timer_cooldown = 1f;
    private float cooldownLength = 0f;
    private float shotDistance;
    private bool onCooldown = false;



    #endregion


    public override void EnterState(PlayerStateManager manager)
    {

        // Saves a reference to the player state manager
        playerManager = manager;
        cooldownLength = _timer_cooldown;
        playerManager.projection.line.enabled = true;
        playerManager._bombAmmoText.enabled = true;
        playerManager._bombAmmoText.text = playerManager._bombAmmo.ToString();

    }

    public override void UpdateState(PlayerStateManager manager)
    {


        HandleCooldown();

        if (playerManager != null) 
        {

            HandleInput();

            // Simulates the barrel to make sure the trajectory visualisation is correct
            playerManager.projection.SimulateTrajectory(playerManager._ballPrefab, playerManager._ballSpawn.position, playerManager._ballSpawn.forward * playerManager._force);

        }

    }

    public override void ExitState(PlayerStateManager manager)
    {

        playerManager.projection.line.positionCount = 0;
        playerManager.projection.line.enabled = false;
        playerManager._bombAmmoText.enabled = false;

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
        Vector3 mousePositionInWorld = playerManager.input.Player.Cursor.ReadValue<Vector2>();
        if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePositionInWorld), out hit, Mathf.Infinity, ~playerManager._nonNavigableLayer))
        {

            Vector3 targetPosition = new Vector3(hit.point.x, playerManager._barrelPivot.position.y, hit.point.z);

            // Clamped distance, between player and target, to avoid NaN errors.
            shotDistance = Mathf.Clamp(Vector3.Distance(playerManager._barrelPivot.position, targetPosition), 0, 10);

        }

        // Angle calculation.
        float gravity = -9.8f;
        shotAngle = 0.5 * Mathf.Asin((gravity * shotDistance) / Mathf.Pow(playerManager._force, 2));

        // Update barrel angle.
        playerManager._barrelPivot.localRotation = Quaternion.Euler((float)(shotAngle * Mathf.Rad2Deg), 0, 0);

        #endregion


        if (playerManager.input.Player.Fire.WasReleasedThisFrame() && !onCooldown && playerManager._bombAmmo > 0)
        {
            onCooldown = true;
            OnFire();
        }

    }

    private void OnFire() 
    {
   
        // Spawn bomb and add force along trajectory line
        var bombObject = Object.Instantiate(playerManager._ballPrefab, playerManager._ballSpawn.position, playerManager._ballSpawn.rotation);
        bombObject.GetComponent<Bomb>().Init(playerManager._ballSpawn.forward * playerManager._force, false);

        // Update ammo count and UI
        playerManager._bombAmmo -= 1;
        playerManager._bombAmmoText.text = playerManager._bombAmmo.ToString();

        // TODO : Add launch particles

    }
}
