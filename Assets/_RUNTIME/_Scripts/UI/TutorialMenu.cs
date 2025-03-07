using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialMenu : MonoBehaviour
{
    private PlayerStateManager pm;
    private EscapeAndPauseTime et;
    private CameraController cc;

    private void Awake()
    {
        pm = FindFirstObjectByType<PlayerStateManager>();
        et = FindFirstObjectByType<EscapeAndPauseTime>();
        cc = FindFirstObjectByType<CameraController>();
    }
    void Start()
    {
        //Prevent player action
        pm.enabled = false;
        et.enabled = false;
        cc.enabled = false;
        Time.timeScale = 1e-05f;
    }

    public void enableTime()
    {
        Time.timeScale = 1;
        pm.enabled = true;
        et.enabled = true;
        cc.enabled = true;
    }

}
