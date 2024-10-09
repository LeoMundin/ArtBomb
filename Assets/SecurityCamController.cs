using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityCamController : MonoBehaviour
{
    [SerializeField] private Animator leosAnimation;

    private TurnStateManager turnStateManager;


    void Awake()
    {
        turnStateManager = GetComponent<TurnStateManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (turnStateManager.isActive)
        {
            OnScan();
        }
    }

    void OnScan()
    {
        leosAnimation.SetBool("Trigger", true);
        StartCoroutine(ResetBool(1f));
    }


    private IEnumerator ResetBool(float delay)
    {
        yield return new WaitForSeconds(delay);
        leosAnimation.SetBool("Trigger", false);
    }
}
