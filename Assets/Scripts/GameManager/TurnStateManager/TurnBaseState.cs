using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TurnBaseState : MonoBehaviour
{
    public abstract void UpdateState(TurnStateManager manager);
}
