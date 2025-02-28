using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardAttackState : GuardBaseState
{

    #region Variables

    private bool onCooldown;

    #endregion

    // Constructor
    public GuardAttackState(GuardStateContext context) : base(context) { }

    public override void EnterState()
    {

        // Disable the FOV cone.
        context.fovMeshRenderer.enabled = false;
        context.guardDetection.enabled = false;

    }

    public override void UpdateState( )
    {

        Debug.Log("Attacking");

        // Stop Move.
        context.navAgent.isStopped = true;
        // Face player, lock on
        context.meshTransform.LookAt(context.detectedTargetTransform.position);
        // fire projectile to player
        if (!onCooldown) 
        {
           MonoBehaviour.Instantiate(context.bulletPrefab, context.bulletSpawnPointTransform.position, context.bulletSpawnPointTransform.rotation);
           context.StartCoroutine(Cooldown());
        }

        // projectile hits, player takes damage

        // repeate while player still visable, with slight cooldown
        




















        //context.transform.LookAt(PlayerSingleton.Instance.playerObj.transform.position);

        //// If the player comes close enough to be attacked and can be seen, then the guard will attack.
        //float distanceFromPlayer = Vector3.Distance(context.transform.position, PlayerSingleton.Instance.transform.position);


        //if (distanceFromPlayer >= context._attackRange)
        //{
        //    Debug.Log("Searching");
        //    context.SwitchState(context.searchState);
        //}


        
        //if (distanceFromPlayer <= manager._attackRange && manager._targetSpotted && manager._targetTag == "Player")
        //{
        //    Debug.DrawLine(manager.transform.position, PlayerSingleton.Instance.transform.position,Color.red);
        //    //Attack
        //    Attack(manager);
        //}
        


    }

    //private void Attack( )
    //{

    //    if (!onCooldown) 
    //    {
    //        PlayerSingleton.Instance.playerObj.GetComponentInChildren<Health>().TakeDamage(manager._attackDamage);
    //        manager.StartCoroutine(Cooldown());
    //    }

    //}


    /// <summary>
    /// Cooldown inbetween each search area
    /// </summary>
    IEnumerator Cooldown()
    {
        onCooldown = true;

        yield return new WaitForSeconds(context.attackCooldownDuration);

        onCooldown = false;
    }

    public override void TransitionState()
    {

        // Re-enable the FOV cone.
        context.fovMeshRenderer.enabled = true;
        context.guardDetection.enabled = true;

    }

}
