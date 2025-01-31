using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TEST_Launcher : MonoBehaviour
{


    private PlayerInput input;
    private Vector2 mousePos;
    public PaintLauncher paintLauncher;


    void Awake()
    {
        input = new PlayerInput();
    }

    void LaunchParticles()
    {
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        paintLauncher.FireParticle(ray);
    }




    #region Unity Input Handling

    private void OnEnable()
    {
        input.Enable();
        input.Player.Cursor.performed += ctx => mousePos = ctx.ReadValue<Vector2>();
        input.Player.Fire.performed += ctx => LaunchParticles();
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.Cursor.performed -= ctx => mousePos = ctx.ReadValue<Vector2>();
        input.Player.Fire.performed -= ctx => LaunchParticles();

    }

    #endregion

}
