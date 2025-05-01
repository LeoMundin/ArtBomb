using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using static UnityEditor.PlayerSettings;

public class PlayerAnimatorController : MonoBehaviour
{

    #region Variables

    [SerializeField] private Animator anim;
    [SerializeField] private NavMeshAgent agent;

    [SerializeField] private string TURN_X_FLOAT = "X Turn";
    [SerializeField] private string VELOCITY_FLOAT = "Velocity";
    [SerializeField] private string GUN_EQUIP_BOOL = "GunEquiped";
    [SerializeField] private string BOMB_EQUIP_BOOL = "BombEquipped";
    [SerializeField] private string SPRAY_EQUIP_BOOL = "SprayEquipped";
    [SerializeField] private string GUN_SHOOT_TRIGGER = "ShootTrigger";
    [SerializeField] private string THROW_TRIGGER = "ThrowTrigger";
    [SerializeField] private string SPRAY_TRIGGER = "SprayTrigger";

    private PlayerInput input;
    private Vector2 cursorPositionDelta;

    #endregion


    private void Awake()
    {
        input = new PlayerInput();
    }


    private void Update()
    {

        AnimaterStationaryTurn();

        AnimateWalk();

    }


    #region Gun

    public void SetGunEquipedCondition(bool state)
    {
        anim.SetBool(GUN_EQUIP_BOOL, state);
    }

    public void TriggerShoot()
    {
        anim.SetTrigger(GUN_SHOOT_TRIGGER);
    }

    #endregion

    #region Bomb

    public void SetBombEquippedCondition(bool state)
    {
        anim.SetBool(BOMB_EQUIP_BOOL, state);
    }

    public void TriggerThrow()
    {
        anim.SetTrigger(THROW_TRIGGER);
    }

    #endregion

    #region Throw

    public void SetSprayEquippedCondition(bool state)
    {
        anim.SetBool(SPRAY_EQUIP_BOOL, state);
    }

    public void TriggerSpray()
    {
        anim.SetTrigger(SPRAY_TRIGGER);
    }

    #endregion 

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
