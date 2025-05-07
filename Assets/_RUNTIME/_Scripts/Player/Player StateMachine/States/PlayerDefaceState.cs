using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Cinemachine.Utility;


public class PlayerDefaceState : PlayerBaseState
{
    #region Variables

    private PlayerStateManager pm;
    private ScoreManager scoreManager;
    private bool inputPressed;
    private Text reloadText;

    [Header("Defacing settings")]
    private LayerMask defaceableLayer;
    private ParticleSystem sprayEffect;
    private float sprayRadius;
    private float coolDownTime = 2f;
    private float sprayDamage;
    private FOVDetection enableSpray;
    private GameObject Fovgameobject;
    private Image sprayReload;
    private Animator _animator;
    private PlayerMovement movement;
    private LookAtMouse lookToMouse;

    #endregion

    /// <summary>
    /// Hugh is commenting This is the entrance state.
    /// Minimal but valid comments - Leo (Lord and master of the code base)
    /// </summary>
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
        enableSpray = pm._FovVisuals;
        Fovgameobject = pm._fovGameobject;
        sprayReload = pm._sprayReload;
        movement = pm.movement;
        lookToMouse = pm.lookToMouse;
        reloadText = pm._sprayReloadText;

        enableSpray.enabled = true;
        Fovgameobject.SetActive(true);

        pm.animatorController.SetSprayEquippedCondition(true);


    }   

    public override void UpdateState(PlayerStateManager manager)
    {
        pm._sprayCanImage.enabled = true;
        Vector3 cursorPos = Input.mousePosition;
        pm._sprayCanImage.transform.position = new Vector2(cursorPos.x + 36, cursorPos.y - 32);
        OnSpray();

        if (pm.input.Player.DefaceReload.WasPressedThisFrame())
        {
            AudioManager_.instance.PlayOneShot(FMODEvents.instance.SprayReload, pm.transform.position);
            sprayReload.fillAmount += 0.25f;

            if (sprayReload.fillAmount >= 1)
            {
                reloadText.text = "";
            }
        }
    }



    public override void ExitState(PlayerStateManager manager)
    {

        pm.animatorController.SetSprayEquippedCondition(false);

        pm.input.Player.DefaceReload.performed -= ctx => Reload();
        enableSpray.enabled = false;
        Fovgameobject.SetActive(false);
        pm._sprayCanImage.enabled = false;
    }

    void OnSpray()
    {

        Vector2 mousePos = pm.input.Player.Cursor.ReadValue<Vector2>();

        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;
        
        // if the mouse hits a defaceable object, the player has provided input, and the object is in range
        if (Physics.Raycast(ray, out hit, Mathf.Infinity, defaceableLayer) && pm.input.Player.Select.IsPressed() && Physics.CheckSphere(pm.transform.position, sprayRadius, defaceableLayer) && (pm._sprayUsed == true))
        { 
            Spray(hit.collider.GetComponent<Health>());
        }
    }
    void Reload()
    {
        pm._sprayUsed = true;
    }

    public void Spray(Health health)
    {
        movement.enabled = false;
        lookToMouse.enabled = false;
        pm.transform.LookAt(health.transform.position);
        //Change this to use the binding in the input system (Commented out line does not work but is on the way to the solution)
        //reloadText.text = "Mash '" + pm.input.Player.DefaceReload.GetBindingDisplayString(0) + "' to reload";
        reloadText.text = "Mash 'R' to reload";
        if (inputPressed) return;
        pm._sprayUsed = false;
        AudioManager_.instance.PlayOneShot(FMODEvents.instance.SprayCan, pm.transform.position);
        Health targetHealth = health;
        sprayReload.fillAmount = 0;
        SprayTarget(targetHealth);


        pm.StartCoroutine(Cooldown());
    }

    private void SprayTarget(Health targetHealth)
    {

        pm.animatorController.TriggerSpray();

        // Launches spray particle
        sprayEffect.Play();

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
        //sprayEffect.Stop();
        movement.enabled = true;
        lookToMouse.enabled = true;

        inputPressed = false;
    }


}
