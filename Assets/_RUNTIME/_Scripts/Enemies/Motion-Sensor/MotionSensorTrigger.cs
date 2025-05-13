using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MotionSensorTrigger : MonoBehaviour
{

    #region Variables

    [SerializeField] private MotionSensorStateContext motionSensorStateContext;
    [SerializeField] private string TARGET_TAG = "Player";

    #endregion

    /// <summary>
    /// Simply checks if the collided object had the same tag as the target, then sets the motion sensor to its alert state.
    /// </summary>
    /// <param name="other"> The Collider of the object which passed through the trigger box. </param>
    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == TARGET_TAG)
        {
            Debug.Log("Detected Player");
            motionSensorStateContext.stateMachine.SwitchState(MotionSensorStateMachine.EMotionSensorStateKey.Alert);
            AudioManager_.instance.PlayOneShot(FMODEvents.instance.SeenByCamera, transform.position);
        }

    }
}
