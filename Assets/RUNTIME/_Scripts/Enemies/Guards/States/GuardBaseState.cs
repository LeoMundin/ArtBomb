using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GuardBaseState
{

    public GuardStateContext Context;

    public GuardBaseState(GuardStateContext context)
    {
        Context = context;
    }

    public abstract void UpdateState();

    public abstract void EnterState();

    public abstract void ExitState();
}
