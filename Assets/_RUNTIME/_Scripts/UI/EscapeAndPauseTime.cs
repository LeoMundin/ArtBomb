using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EscapeAndPauseTime : MonoBehaviour
{
    #region Variables

    [SerializeField] private float time;
    [SerializeField] private GameObject Pause;
    private PlayerStateManager pm;
    private bool isPaused;
    private CameraController cc;
    [SerializeField] private GameObject firstPauseMenu;

    #endregion

    private void Start()
    {
        isPaused = false;
        pm = FindFirstObjectByType<PlayerStateManager>();
        cc = FindFirstObjectByType<CameraController>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isPaused)
        {
            AudioManager_.instance.PlayOneShot(FMODEvents.instance.Button, gameObject.transform.position);
            pauseGame();
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && isPaused)
        {
            AudioManager_.instance.PlayOneShot(FMODEvents.instance.Button, gameObject.transform.position);
            resumeGame();
        }
    }

    //These functions need to be public as they are used by the pause menu
    public void pauseGame()
    {
        pm.enabled = false;
        cc.enabled = false;
        Pause.SetActive(true);
        isPaused = true;
        firstPauseMenu.SetActive(true);
        Time.timeScale = time;
    }

    public void resumeGame()
    {
        cc.enabled = true;
        Pause.SetActive(false);
        firstPauseMenu?.SetActive(false);
        Time.timeScale = 1;
        isPaused = false;
        pm.enabled = true;
    } 
}

