using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using static UnityEditor.PlayerSettings;

public class PlayerAnimatorController : MonoBehaviour
{
    #region Variables

    public Animator anim;
    public NavMeshAgent agent;

    private PlayerInput input;
    private Vector2 cursorPositionDelta;

    [SerializeField] private string TURN_X_FLOAT = "X Turn";
    [SerializeField] private string VELOCITY_FLOAT = "Velocity";


    #endregion


    private void Awake()
    {
        input = new PlayerInput();
    }


    private void AnimaterStationaryTurn()
    {
        if (Mathf.Clamp(cursorPositionDelta.normalized.y, -0.1f, 0.1f) == 0 && agent.velocity.magnitude == 0)
        {
            anim.SetFloat(TURN_X_FLOAT, Mathf.Clamp(cursorPositionDelta.normalized.x, -0.1f, 0.1f));
        }
    }


    private void AnimateWalk()
    {
        anim.SetFloat(VELOCITY_FLOAT, agent.velocity.magnitude);
    }


    private void Update()
    {

        AnimaterStationaryTurn();

        AnimateWalk();

    }



    private void OnEnable()
    {
        input.Enable();
        input.Player.CursorDelta.performed += ctx => cursorPositionDelta = ctx.ReadValue<Vector2>();
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.CursorDelta.performed -= ctx => cursorPositionDelta = ctx.ReadValue<Vector2>();
    }

}
