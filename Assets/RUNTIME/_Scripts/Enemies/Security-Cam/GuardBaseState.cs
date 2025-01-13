using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CamBaseState : MonoBehaviour
{
    public abstract void UpdateState(CamStateManager manager);

    public abstract void EnterState(CamStateManager manager);
}
