using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class GuardAnimatorController : MonoBehaviour
{

    #region Variables

    [HideInInspector] public Animator anim;

    [SerializeField] private string INVESTIGATE_TRIGGER = "Investigate";
    [HideInInspector] public bool investigatingFlag;

    [SerializeField] private string CHASE_BOOl = "Chasing";

    [SerializeField] private string HOSTILE_BOOL = "Hostile";

    #endregion

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }


    #region Investigation

    public void TriggerInvestigate()
    {
        anim.SetTrigger(INVESTIGATE_TRIGGER);
        StartCoroutine(InvestigateCooldown());
    }

    /// <summary>
    /// Cooldown inbetween each investigation
    /// </summary>
    IEnumerator InvestigateCooldown()
    {
        
        investigatingFlag = true;

        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).normalizedTime);

        investigatingFlag = false;

    }

    #endregion


    public void SetChaseCondition(bool state)
    {
        anim.SetBool(CHASE_BOOl, state);
    }


    public void SetHostileCondition(bool state)
    {
        anim.SetBool(HOSTILE_BOOL, state);
    }

}
