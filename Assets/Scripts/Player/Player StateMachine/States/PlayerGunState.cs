using Mono.Cecil.Cil;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerGunState : PlayerBaseState
{
    #region Variables

    // put variables that need to be accessed from the inspector on the player state manager and store a refernence to that in here
    private PlayerStateManager pm;
    private Ray ray;
    private RaycastHit hit;

    #endregion

    public override void EnterState(PlayerStateManager manager)
    {
        Debug.Log("Gun State");
        pm = manager;
        pm._gunLineRenderer.enabled = true;
    }

    public override void UpdateState(PlayerStateManager manager)
    {
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Physics.Raycast(ray, out hit, Mathf.Infinity);

        pm._gunLineRenderer.SetPosition(0, pm._playerTransform.position);
        pm._gunLineRenderer.SetPosition(1, hit.point);
    }

    public override void ExitState(PlayerStateManager manager)
    {
        pm._gunLineRenderer.enabled = false;
    }
}
