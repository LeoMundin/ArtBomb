using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardCollisionDetect : MonoBehaviour
{

    [SerializeField] private GuardStateContext stateContext;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Player" && stateContext != null)
        {
            Debug.Log("Collided with player");
            stateContext.detectedTargetTransform = collision.transform;
            stateContext.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Chase);  
        }

    }
}
