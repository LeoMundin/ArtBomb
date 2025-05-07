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
    private GameObject chargingEffectInstance;

    #endregion

    public override void EnterState()
    {

        // Disable the FOV cone.
        context.ToggleFOV(false);

        context.animatorController.SetAttackingCondition(true);

        // Start the cooldown off straight away to prevent "Insta locking" to the target.
        context.StartCoroutine(AttackCooldown());

    }

    public override void UpdateState( )
    {

        HandleTransitions();

        AttackFOVTarget();

    }

    public override void TransitionState()
    {

        MonoBehaviour.Destroy(chargingEffectInstance);

        // Re-enable the FOV cone.
        context.ToggleFOV(true);

        Debug.Log(context.navAgent.destination);

    }

    public override void HandleTransitions()
    {

        // When within attack range, attack.
        float distanceFromAttackTarget = Vector3.Distance(context.detectedTargetTransform.position, context.guardMeshTransform.position);
        if (distanceFromAttackTarget > context.ATTACK_RANGE )
        {
            Debug.Log("Switching to Chase");
            context.animatorController.SetAttackingCondition(false);
            context.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Chase);
        }


    }


    /// <summary>
    /// Stops the nav agent, turns to aim at the fov target and fires a projectile in its direction after a cooldown.
    /// </summary>
    private void AttackFOVTarget()
    {

        // When an obstacle is blocking view, chase
        RaycastHit hit;
        if (context.detectedTargetTransform.tag == "Player")
        {

            if(Physics.Raycast(context.projectileSpawnPointTransform.position, context.projectileSpawnPointTransform.forward, out hit, context.ATTACK_RANGE, context.playerLayer))
            {
                

                // Adjust the position of the target to prevent it from miscalculating its aim.
                Vector3 adjustedTargetPosition = new Vector3(context.detectedTargetTransform.position.x, context.guardMeshTransform.position.y, context.detectedTargetTransform.position.z);
                context.guardMeshTransform.LookAt(adjustedTargetPosition);

                

                if (onCooldown)
                {

                    return;

                }

                context.navAgent.isStopped = true;

                FireProjectile();

                context.StartCoroutine(AttackCooldown());
            }
            else
            {
                context.navAgent.isStopped = false;
                context.navAgent.SetDestination(context.detectedTargetTransform.position);
            }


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

        AudioManager_.instance.PlayOneShot(FMODEvents.instance.robotGun, context.transform.position);

    }


    /// <summary>
    /// Cooldown inbetween each search area
    /// </summary>
    IEnumerator AttackCooldown()
    {
        onCooldown = true;

        chargingEffectInstance = MonoBehaviour.Instantiate(context.chargingEffectPrefab, context.projectileSpawnPointTransform.position, Quaternion.identity);
        chargingEffectInstance.transform.SetParent(context.projectileSpawnPointTransform);

        yield return new WaitForSeconds(context.ATTACK_COOLDOWN_DURATIION);

        MonoBehaviour.Destroy(chargingEffectInstance);


        onCooldown = false;
    }



}
