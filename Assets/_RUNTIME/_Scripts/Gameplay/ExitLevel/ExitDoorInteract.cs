using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoorInteract : InteractBase
{
    [HideInInspector] public ScoreManager _sm;
    [SerializeField] private int scoreThreshold;
    private void Awake()
    {
        _sm = FindFirstObjectByType<ScoreManager>();
    }

    public override void OnInteract()
    {
        Debug.Log("Attempt to score threshold");
        if (_sm.highScore >= scoreThreshold)
        {
            Debug.Log("Attempt to main menu");
            SceneManager.LoadScene("MAIN_MENU_SCENE"); //Switch to correct scene
            Debug.Log("Switched to main menu");
        }

    }
}