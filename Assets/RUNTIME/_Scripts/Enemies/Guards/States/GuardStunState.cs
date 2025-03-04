using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardStunState : GuardBaseState
{

    /// <summary>
    /// Constructs this class passing the context to the base constructor.
    /// </summary>
    /// <param name="context"> class containing variables needed by guard states. </param>
    public GuardStunState(GuardStateContext context) : base(context) { }


    #region Variables

    private bool isStunned;

    #endregion


    public override void EnterState()
    {

        Debug.Log("Stunned");
        // Starts the stun cooldown.
        context.StartCoroutine(StunCooldown());

    }

    public override void UpdateState()
    {

        // Waits for the stun duration before setting value back to false and returning to the previous state.
        if (!isStunned)
        {
            context.stateMachine.SwitchToPreviousState();
        }

    }

    public override void TransitionState()
    {

    }

    public override void HandleTransitions()
    {

    }

    /// <summary>
    /// Sets the "isStunned" bool to true for the length of the stun duration, then reduces the stun duration by the reduction amount.
    /// </summary>
    IEnumerator StunCooldown()
    {
        isStunned = true;

        yield return new WaitForSeconds(context.stunDuration);

        context.stunDuration -= context.STUN_REDUCTION_AMOUNT;

        isStunned = false;
    }

}
