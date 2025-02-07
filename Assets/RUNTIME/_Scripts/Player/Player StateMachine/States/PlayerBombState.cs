using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PlayerBombState : PlayerBaseState
{

    #region Variables

    private PlayerStateManager pm;
    private bool onCooldown = false;
    [SerializeField] private float _timer_cooldown = 4f;
    private float timer = 0f;

    #endregion


    public override void EnterState(PlayerStateManager manager)
    {

        // Saves a reference to the player state manager
        pm = manager;
        timer = _timer_cooldown;
        pm._bombAmmoText.enabled = true;
        pm._bombAmmoText.text = pm._bombAmmo.ToString();
    }

    public override void UpdateState(PlayerStateManager manager)
    {

        if (onCooldown == true)
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                timer = _timer_cooldown;
                onCooldown = false;

                // a delayed action could be called from here
                // once the lock-out period expires
            }
        }

        // Error checking prevents function calls if the is no refernece to the state manager
        if (pm != null) 
        {

            HandleInput();

            // follows the barrel to make sure the trajectory is correct
            pm.projection.SimulateTrajectory(pm._ballPrefab, pm._ballSpawn.position, pm._ballSpawn.forward * pm._force);

        }

    }

    public override void ExitState(PlayerStateManager manager)
    {
        pm.projection.line.positionCount = 0;
        pm._bombAmmoText.enabled = false;
    }

    private void HandleInput()
    {
        // Reads aim input and rotates the barel pivot
        Vector2 aimInput = pm.input.Player.Aim.ReadValue<Vector2>();
        // flips the axis so up goes up ect
        Vector2 realInput = new Vector2(aimInput.y, -aimInput.x);
        pm._barrelPivot.Rotate(-realInput * pm._rotateSpeed * Time.deltaTime);
        

        if (pm.input.Player.Fire.WasReleasedThisFrame() && !onCooldown && pm._bombAmmo > 0)
        {
            onCooldown = true;
            OnFire();
            SoundManager.Playsound(SoundType.Throw);
        }

    }

    // TODO - THIS NEEDS COMMENTING
    private void OnFire() 
    {
   
        var spawned = Object.Instantiate(pm._ballPrefab, pm._ballSpawn.position, pm._ballSpawn.rotation);

        spawned.GetComponent<Bomb>().Init(pm._ballSpawn.forward * pm._force, false);
        pm._bombAmmo -= 1;
        pm._bombAmmoText.text = pm._bombAmmo.ToString();
        //pm._launchParticles.Play(); TODO
    }
}
