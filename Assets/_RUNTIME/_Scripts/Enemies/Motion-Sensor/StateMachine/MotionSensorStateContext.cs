using UnityEngine;
using UnityEngine.Assertions;

public class MotionSensorStateContext : MonoBehaviour
{

    #region Variables

    [Header("General")]
    public MotionSensorStateMachine stateMachine;
    public MeshRenderer detectionAreaMeshRenderer;
    public Color detectionActiveColour;
    public Color detectionInactiveColour;

    [Header("Alert")]
    public Transform alertOrigin;
    public float ALERT_COOLDOWN_DURATION = 2f;
    public float ALERT_RADIUS = 30f;
    public LayerMask guardLayer;

    #endregion


    private void Awake()
    {

        stateMachine = GetComponent<MotionSensorStateMachine>();

        AssertContext();

    }

    /// <summary>
    /// Asserts all of the variables used in the Motion Sensor State context, to ensure that everything is assigned an appropriate value.
    /// </summary>
    private void AssertContext()
    {

        Assert.IsNotNull(stateMachine,string.Format("State machine cannot be null on {0}.",this.name));

        // TODO : Add other variables

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(alertOrigin.position, ALERT_RADIUS);
    }

}
