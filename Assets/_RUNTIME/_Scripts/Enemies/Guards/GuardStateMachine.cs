using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using System.Linq;

[RequireComponent(typeof(GuardStateContext))]
public class GuardStateMachine : MonoBehaviour
{

    #region Variables

    private GuardStateContext context;
    public Dictionary<EGuardStateKey,GuardBaseState> States { get; private set; } = new Dictionary<EGuardStateKey,GuardBaseState>();

    public GuardBaseState currentState { get; private set; }
    public GuardBaseState previousState { get; private set; }


    public enum EGuardStateKey
    {
        Patrol,
        Search,
        Attack,
        Chase,
        Stun,
        InvestigateCam
    }

    #endregion


    /// <summary>
    /// Constructs an instance of each state, adding it to the dictionary, passing it this objects context and assigning them each to the correct state key.
    /// </summary>
    private void InstantiateStates()
    {
        States.Add(EGuardStateKey.Patrol, new GuardPatrolState(context));
        States.Add(EGuardStateKey.Search, new GuardSearchState(context));
        States.Add(EGuardStateKey.Attack, new GuardAttackState(context));
        States.Add(EGuardStateKey.Chase, new GuardChaseState(context));
        States.Add(EGuardStateKey.Stun, new GuardStunState(context));
        States.Add(EGuardStateKey.InvestigateCam, new GuardInvestigateCameraState(context));
    }


    private void Awake()
    {

        context = GetComponent<GuardStateContext>();
        Assert.IsNotNull(context, string.Format("No state context has been assigned to {0}", this.name));

        InstantiateStates();

        Assert.IsNotNull(States[EGuardStateKey.Patrol], string.Format("No Patrol state available for {0}", this.name));
        currentState = States[EGuardStateKey.Patrol];

    }


    private void Start() => currentState.EnterState();

    private void Update() => currentState.UpdateState();

    public void SwitchToPreviousState()
    {
        currentState = previousState;
    }

    public void SwitchState(EGuardStateKey stateKey)
    {

        previousState = currentState;

        currentState.TransitionState();
        currentState = States[stateKey];
        currentState.EnterState();
    }

}
