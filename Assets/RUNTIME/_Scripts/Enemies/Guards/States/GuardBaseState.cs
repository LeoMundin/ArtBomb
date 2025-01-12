using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GuardBaseState
{
    public abstract void UpdateState(GuardStateManager manager);

    public abstract void EnterState(GuardStateManager manager);

    public abstract void ExitState(GuardStateManager manager);
}
