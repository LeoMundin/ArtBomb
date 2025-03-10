using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MotionSensorTrigger : MonoBehaviour
{
    #region Variables

    [SerializeField] private MotionSensorStateContext motionSensorStateContext;
    [SerializeField] private string TARGET_TAG = "Player";

    #endregion

    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == TARGET_TAG)
        {
            Debug.Log("Detected Player");
            motionSensorStateContext.stateMachine.SwitchState(MotionSensorStateMachine.EMotionSensorStateKey.Alert);
        }
    }
}
