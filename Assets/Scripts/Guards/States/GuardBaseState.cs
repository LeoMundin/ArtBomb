using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GuardBaseState : MonoBehaviour
{
    public abstract void UpdateState(GuardStateManager manager);

    public abstract void EnterState(GuardStateManager manager);
}
