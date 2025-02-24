using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardAttackState : GuardBaseState
{

    private bool onCooldown;


    // Constructor
    public GuardAttackState(GuardStateContext context) : base(context) { }

    public override void EnterState()
    {

        //Debug.Log("Attacking");

        //context._fovVisualization.SetActive(false);

    }

    public override void UpdateState( )
    {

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
    //IEnumerator Cooldown()
    //{
    //    onCooldown = true;

    //    yield return new WaitForSeconds(1.5f);

    //    onCooldown = false;
    //}

    public override void TransitionState()
    {
        //manager._fovVisualization.SetActive(true);
    }

}
