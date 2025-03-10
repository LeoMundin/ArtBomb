using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using System.Linq;

[RequireComponent(typeof(MotionSensorStateContext))]
public class MotionSensorStateMachine : MonoBehaviour
{

    #region Variables

    private MotionSensorStateContext context;

    public Dictionary<EMotionSensorStateKey, MotionSensorBaseState> States { get; private set; } = new Dictionary<EMotionSensorStateKey, MotionSensorBaseState>();
    public MotionSensorBaseState currentState { get; private set; }
    public MotionSensorBaseState previousState { get; private set; }

    #endregion

    public enum EMotionSensorStateKey
    {
        Idle,
        Alert,
    }

    /// <summary>
    /// Constructs an instance of each state, adding it to the dictionary, passing it this objects context and assigning them each to the correct state key.
    /// </summary>
    private void InstantiateStates()
    {
        States.Add(EMotionSensorStateKey.Idle, new MotionSensorIdleState(context));
        States.Add(EMotionSensorStateKey.Alert, new MotionSensorAlertState(context));

    }


    private void Awake()
    {

        context = GetComponent<MotionSensorStateContext>();
        Assert.IsNotNull(context, string.Format("No state context has been assigned to {0}", this.name));

        InstantiateStates();

        Assert.IsNotNull(States[EMotionSensorStateKey.Idle], string.Format("No Patrol state available for {0}", this.name));
        currentState = States[EMotionSensorStateKey.Idle];

    }


    private void Start() => currentState.EnterState();

    private void Update() => currentState.UpdateState();

    public void SwitchToPreviousState()
    {
        currentState = previousState;
    }

    public void SwitchState(EMotionSensorStateKey stateKey)
    {
        previousState = currentState;

        currentState.TransitionState();
        currentState = States[stateKey];
        currentState.EnterState();
    }

}
