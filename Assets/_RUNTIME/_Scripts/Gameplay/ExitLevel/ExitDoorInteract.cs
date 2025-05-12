using FMOD.Studio;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ExitDoorInteract : InteractBase
{
    #region Variables
    [HideInInspector] public ScoreManager sm;
    [SerializeField] private int scoreThreshold;
    [SerializeField] private string nextLevel;
    [SerializeField] private TextMeshPro interactText;
    [SerializeField] private PlayerStateManager pm;
    [SerializeField] private GameObject exitMenu;
    [SerializeField] private TextMeshProUGUI exitScore;
    [SerializeField] private CameraController cc;
    #endregion

    private void Start()
    {
        sm = FindFirstObjectByType<ScoreManager>();
        pm = FindFirstObjectByType<PlayerStateManager>();
        cc = FindFirstObjectByType<CameraController>();
        interactText.text = "";
    }



    private void Update()
    {
        if (sm.highScore >= scoreThreshold)
        {
            interactText.text = "Press " + pm.input.Player.Interact.GetBindingDisplayString() + " to escape";
        }
    }

    public override void OnInteract()
    {
        if (sm.highScore >= scoreThreshold)
        {
            pm.playerFootsteps2.stop(STOP_MODE.IMMEDIATE);
            AudioManager_.instance.PlayOneShot(FMODEvents.instance.Door, gameObject.transform.position);
            pm.gameObject.SetActive(false);
            cc.enabled = false;
            exitMenu.SetActive(true);
            exitScore.text = "Score: " + sm.highScore.ToString();
            Time.timeScale = 0.00001f;

        }

    }
}
