using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseState : MonoBehaviour
{
    public abstract void UpdateState(StateManager manager);

    public abstract void EnterState(StateManager manager);
}
