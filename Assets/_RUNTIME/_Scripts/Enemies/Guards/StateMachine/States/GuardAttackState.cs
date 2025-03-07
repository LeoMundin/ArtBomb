using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardAttackState : GuardBaseState
{

    /// <summary>
    /// Constructs this class passing the context to the base constructor.
    /// </summary>
    /// <param name="context"> class containing variables needed by guard states. </param>
    public GuardAttackState(GuardStateContext context) : base(context) { }

    #region Variables

    private bool onCooldown;

    #endregion

    public override void EnterState()
    {

        Debug.Log("Attacking");

        // Disable the FOV cone.
        context.ToggleFOV(false);

        // Start the cooldown off straight away to prevent "Insta locking" to the target.
        context.StartCoroutine(AttackCooldown());

    }

    public override void UpdateState( )
    {

        HandleTransitions();

        // TODO : Play attack ready animation.
        AttackFOVTarget();

    }

    public override void TransitionState()
    {

        // Re-enable the FOV cone.
        context.ToggleFOV(true);

    }

    public override void HandleTransitions()
    {

        float distanceFromAttackTarget = Vector3.Distance(context.detectedTargetTransform.position, context.meshTransform.position);

        // When the target is out of attack range, chase.
        if (distanceFromAttackTarget > context.ATTACK_RANGE )
        {
            context.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Chase);
        }


    }

    /// <summary>
    /// Stops the nav agent, turns to aim at the fov target and fires a projectile in its direction after a cooldown.
    /// </summary>
    private void AttackFOVTarget()
    {

        context.navAgent.SetDestination(Vector3.zero);
        Vector3 temp = new Vector3(context.detectedTargetTransform.position.x, context.detectedTargetTransform.position.y - 1.4f, context.detectedTargetTransform.position.z);
        context.meshTransform.LookAt(temp);

        if (!onCooldown)
        {
            // TODO : Play attacking animation.
            FireProjectile();
            context.StartCoroutine(AttackCooldown());

        }


    }

    /// <summary>
    /// Instatiates the projectile prefab and applies force to it, along its spawn point's forwards direction.
    /// </summary>
    private void FireProjectile()
    {
        // Instantiate/spawn the bullet prefab.
        Transform projectileSpawnPoint = context.projectileSpawnPointTransform;
        GameObject spawnedProjectile = MonoBehaviour.Instantiate(context.projectilePrefab, projectileSpawnPoint.position, projectileSpawnPoint.rotation);

        //  Add force to the bullet prefab
        spawnedProjectile.GetComponent<Rigidbody>().AddForce(projectileSpawnPoint.forward * context.PROJECTILE_SPEED, ForceMode.Impulse);
    }


    /// <summary>
    /// Cooldown inbetween each search area
    /// </summary>
    IEnumerator AttackCooldown()
    {
        onCooldown = true;

        yield return new WaitForSeconds(context.ATTACK_COOLDOWN_DURATIION);

        onCooldown = false;
    }



}
