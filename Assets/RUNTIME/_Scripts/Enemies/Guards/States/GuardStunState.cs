using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardStunState : GuardBaseState
{

    #region Variables

    private bool stunned;

    #endregion

    // Constructor
    public GuardStunState(GuardStateContext context) : base(context) { }

    public override void EnterState()
    {
        //Debug.Log("Stunned");
        //manager.StartCoroutine(Cooldown());

    }


    public override void UpdateState()
    {
        //if (!stunned) 
        //{
        //    manager.SwitchState(manager.previousState);
        //}
 
    }


    public override void TransitionState()
    {

    }

    //IEnumerator Cooldown()
    //{
    //    stunned = true;

    //    yield return new WaitForSeconds(3f);

    //    stunned = false;
    //}

}
