using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class MotionSensorBaseState
{

    protected MotionSensorStateContext context;

    // Base Constructor
    public MotionSensorBaseState(MotionSensorStateContext context) => this.context = context;
 
    public abstract void EnterState();

    public abstract void UpdateState();

    public abstract void TransitionState();

    public abstract void HandleTransitions();
}
