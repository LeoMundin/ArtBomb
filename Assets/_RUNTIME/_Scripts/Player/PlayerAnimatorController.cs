using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class PlayerAnimatorController : MonoBehaviour
{
    #region Variables

    private PlayerInput input;

    public Animator anim;

    private Vector2 mousePos;


    [SerializeField] private string TURN_X_FLOAT = "X Turn";


    #endregion


    private void Awake()
    {
        input = new PlayerInput();
    }


    public void TurnStationaryPlayer()
    {

        float pos = Mathf.Clamp(mousePos.normalized.x, 0, 1);
        
        anim.SetFloat(TURN_X_FLOAT,pos);
    }


    private void Update()
    {
        TurnStationaryPlayer();
        Debug.Log(pos);
    }


    private void OnEnable()
    {
        input.Enable();
        input.Player.Cursor.performed += ctx => mousePos = ctx.ReadValue<Vector2>();
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.Cursor.performed -= ctx => mousePos = ctx.ReadValue<Vector2>();
    }

}
