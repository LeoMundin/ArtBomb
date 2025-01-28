using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardStunState : GuardBaseState
{

    #region Variables

    private bool stunned;

    #endregion


    public override void EnterState(GuardStateManager manager)
    {
        Debug.Log("Stunned");
        manager.StartCoroutine(Cooldown());

    }


    public override void UpdateState(GuardStateManager manager)
    {
        if (!stunned) 
        {
            manager.SwitchState(manager.previousState);
        }
 
    }


    public override void ExitState(GuardStateManager manager)
    {

    }

    IEnumerator Cooldown()
    {
        stunned = true;

        yield return new WaitForSeconds(3f);

        stunned = false;
    }

}
