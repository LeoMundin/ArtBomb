using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GuardBaseState
{

    protected GuardStateContext context;

    // Base Constructor
    public GuardBaseState(GuardStateContext context) => this.context = context;
 
    public abstract void EnterState();

    public abstract void UpdateState();

    public abstract void TransitionState();

    public abstract void HandleTransitions();
}
