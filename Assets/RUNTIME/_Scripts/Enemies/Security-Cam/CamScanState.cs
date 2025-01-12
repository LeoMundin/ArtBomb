using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamScanState : CamBaseState
{


    [Header("Scan")]
    public Animator _securityCamAnimatior;

    private void Awake()
    {
        _securityCamAnimatior = GetComponent<Animator>();
    }

    public override void EnterState(CamStateManager manager)
    {
        
    }

    public override void UpdateState(CamStateManager manager)
    {
        _securityCamAnimatior.SetBool("Trigger", true);
        StartCoroutine(StopAnimator(manager));  
    }

    IEnumerator StopAnimator(CamStateManager manager)
    {
        yield return new WaitForSeconds(1);
        _securityCamAnimatior.SetBool("Trigger", false);
        //manager.PassTurn(); TODO SWITCH STATE
        StopAllCoroutines();
    }

}
