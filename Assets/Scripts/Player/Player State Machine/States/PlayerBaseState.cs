using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PlayerBaseState : MonoBehaviour
{
    public abstract void UpdateState(PlayerStateManager manager);

    public abstract void EnterState(PlayerStateManager manager);
}
