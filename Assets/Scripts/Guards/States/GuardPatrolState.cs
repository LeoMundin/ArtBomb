using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Splines;

[RequireComponent(typeof(SplineAnimate))]
[RequireComponent(typeof(NavMeshAgent))]
public class GuardPatrolState : GuardBaseState
{

    #region Variables


    #endregion


    public override void EnterState(GuardStateManager manager) 
    {
        // Set the spline animation speed to half the ai movement speed. Then play animator.
        manager._splineAnimator.MaxSpeed = manager._navAgent.speed / 2;
        manager._splineAnimator.Play();

    }

    public override void UpdateState(GuardStateManager manager)
    {


    }

    public override void ExitState(GuardStateManager manager)
    {

    }

}
