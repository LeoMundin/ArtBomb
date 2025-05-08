using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Alows the player to reload the rattle can without having it selected
/// </summary>
public class RatleCanReloadManager : MonoBehaviour
{

    #region Variables

    private PlayerInput input;
    [SerializeField] PlayerStateManager stateManager;

    #endregion

    void Awake()
    {
        input = new PlayerInput();
    }

    void Reload()
    {
        
        if (stateManager.sprayIconUI.fillAmount < 1 && stateManager._sprayUsed) 
        {
            AudioManager_.instance.PlayOneShot(FMODEvents.instance.SprayReload, stateManager.transform.position);
            stateManager.sprayIconUI.fillAmount += 0.25f;
        }
        else
        {
            stateManager._sprayReloadTextUI.text = "";
            stateManager._sprayUsed = false;
        }
    }

    private void OnEnable()
    {
        input.Enable();
        input.Player.DefaceReload.performed += ctx => Reload();
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.DefaceReload.performed -= ctx => Reload();
    }
    

    
}
