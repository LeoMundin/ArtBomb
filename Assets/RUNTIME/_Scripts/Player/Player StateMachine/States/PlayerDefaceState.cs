using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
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
    private float sprayDamage;
    private FieldOfView enableSprey;
    private GameObject Fovgameobject;
    private Image sprayReload;

    #endregion

    /// <summary>
    /// Hugh is commenting This is the enterance state
    /// </summary>
    /// <param name="manager"></param>
    public override void EnterState(PlayerStateManager manager)
    {
        pm = manager;

        pm.input.Player.DefaceReload.performed += ctx => Reload();

        // Store references to variables on the state manager 
        // THIS IF FOR READABILITY NOT FUNCTIONALITY
        defaceableLayer = pm._defaceableLayer;
        sprayEffect = pm._sprayEffect;
        sprayRadius = pm._sprayRadius;
        sprayDamage = pm._sprayDamage;
        enableSprey = pm._FovViduals;
        Fovgameobject = pm._fovGameobeject;
        sprayReload = pm._sprayReload;

        enableSprey.enabled = true;
        Fovgameobject.SetActive(true);


    }   

    public override void UpdateState(PlayerStateManager manager)
    {

        OnSpray();

        if (pm.input.Player.DefaceReload.WasPressedThisFrame())
        {
            sprayReload.fillAmount += 0.5f;
        }
    }



    public override void ExitState(PlayerStateManager manager)
    {
        pm.input.Player.DefaceReload.performed -= ctx => Reload();
        Debug.Log("Exit State");
        enableSprey.enabled = false;
        Fovgameobject.SetActive(false);
    }

    void OnSpray()
    {
        

        Vector2 mousePos = pm.input.Player.Cursor.ReadValue<Vector2>();

        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;
        
        // if the mouse hits a defaceable objct,the player has provided input, adn the object is in range
        if (Physics.Raycast(ray, out hit, Mathf.Infinity, defaceableLayer) && pm.input.Player.Select.IsPressed() && Physics.CheckSphere(pm.transform.position, sprayRadius, defaceableLayer) && (pm._sprayUsed == true))
        { 

            if (inputPressed) return;
            pm._sprayUsed = false;
            Health targetHealth = hit.collider.GetComponent<Health>();
            sprayReload.fillAmount = 0;
            SprayTarget(targetHealth);
 

            pm.StartCoroutine(Cooldown());

            

        }
    }
    void Reload()
    {
        pm._sprayUsed = true;
    }

 

    private void SprayTarget(Health targetHealth)
    {
  
        // Launches spray particle
        GameObject sprayInstance = Object.Instantiate(sprayEffect, new Vector3(pm.transform.position.x + -0.5f, pm.transform.position.y + 0.5f, pm.transform.position.z), pm.transform.rotation);
        Object.Destroy(sprayInstance, 1.5f);

        // Deals damage to target
        if (targetHealth != null)
        {
            targetHealth.TakeDamage(sprayDamage);
        }

    }

    IEnumerator Cooldown()
    {
        inputPressed = true;

        yield return new WaitForSeconds(coolDownTime);

        inputPressed = false;
    }


}
