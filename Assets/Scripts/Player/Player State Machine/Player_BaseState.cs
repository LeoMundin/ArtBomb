using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Player_BaseState
{
    public abstract void UpdateState(PlayerStateManager manager);

    public abstract void StartState(PlayerStateManager manager);
}
