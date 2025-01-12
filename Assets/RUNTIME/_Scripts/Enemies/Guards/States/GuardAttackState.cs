using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardAttackState : GuardBaseState
{

    private float timer;
    private bool onCooldown;

    public override void EnterState(GuardStateManager manager)
    {
        Debug.Log("Attacking");

        manager._fovVisualization.SetActive(false);
    }

    public override void UpdateState(GuardStateManager manager)
    {

        CooldownTimer(manager);

        float distanceFromPlayer = (manager.transform.position - PlayerSingleton.Instance.transform.position).magnitude;
      
        if (distanceFromPlayer <= manager._attackRange && !onCooldown)
        {
            onCooldown = true;
            Debug.Log("Attacking");
            // Play Tazer Animation
            // Damage Player
        }
        else
        {
            manager.SwitchState(manager.searchState);
        }


    }

    private void CooldownTimer(GuardStateManager manager)
    {
        if (onCooldown == true)
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                timer = manager._attackCooldown;
                onCooldown = false;

            }
        }
    }

    public override void ExitState(GuardStateManager manager)
    {
        manager._fovVisualization.SetActive(true);
    }

}
