using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EscapeAndPauseTime : MonoBehaviour
{
    [SerializeField] private float tIME;
    [SerializeField] private GameObject Pause;
    private PlayerStateManager pm;
    private bool isPaused;
    private CameraController cc;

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
            pauseGame();
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && isPaused)
        {
            resumeGame();
        }
    }

    public void pauseGame()
    {
        pm.enabled = false;
        cc.enabled = false;
        Pause.SetActive(true);
        isPaused = true;
        Time.timeScale = tIME;
    }

    public void resumeGame()
    {
        cc.enabled = true;
        Pause.SetActive(false);
        Time.timeScale = 1;
        isPaused = false;
        pm.enabled = true;
    } 
}

