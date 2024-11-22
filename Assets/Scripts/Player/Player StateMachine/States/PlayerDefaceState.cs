using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Windows;

public class PlayerDefaceState : PlayerBaseState
{
    #region Variables

    private PlayerStateManager pm;
    private ScoreManager scoreManager;
    private bool inputPressed;

    [Header("Defacing settings")]
    private LayerMask defaceableLayer;
    private GameObject sprayEffect;
    private float sprayRadius;
    private float coolDownTime;

    #endregion


    public override void EnterState(PlayerStateManager manager)
    {

        scoreManager = GameManagerSingleton.Instance.gameObject.GetComponent<ScoreManager>();

        pm = manager;

        // Store references to variables on the state manager 
        // THIS IF FOR READABILITY NOT FUNCTIONALITY
        defaceableLayer = pm._defaceableLayer;
        sprayEffect = pm._sprayEffect;
        sprayRadius = pm._sprayRadius;
        coolDownTime = pm._coolDownTime;

    }   

    public override void UpdateState(PlayerStateManager manager)
    {

        OnDeface();

    }

    public override void ExitState(PlayerStateManager manager)
    {
        Debug.Log("Exit State");
    }

    void OnDeface()
    {

        Vector2 mousePos = pm.input.Player.Cursor.ReadValue<Vector2>();

        // casts ray from camera near plane, to mouse pos along the cameras frustum (its perspective lines)
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, defaceableLayer))
        {
            if (!inputPressed && pm.input.Player.Select.IsPressed() && Physics.CheckSphere(pm.transform.position, sprayRadius, defaceableLayer))
            {
                inputPressed = true;
                pm.StartCoroutine(Cooldown());

                Debug.Log("Pressed");
                pm.transform.LookAt(hit.point);
                GameObject sprayInstance = Object.Instantiate(sprayEffect, new Vector3(pm.transform.position.x + -0.5f, pm.transform.position.y + 0.5f, pm.transform.position.z), pm.transform.rotation);
                Object.Destroy(sprayInstance, 1.5f );
                Object.Destroy(hit.collider.gameObject, 1);

                // increases the highScore on scoreManager
                Debug.Log("Add Score");
                scoreManager.highScore = ScoreObject.addScore(scoreManager.highScore);

            }

        }
    }

    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(coolDownTime);
        inputPressed = false;
    }


}
