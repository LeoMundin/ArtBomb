using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ExitDoorInteract : InteractBase
{
    [HideInInspector] public ScoreManager _sm;
    [SerializeField] private int scoreThreshold;
    [SerializeField] private string nextLevel;
    [SerializeField] private TextMeshPro interactText;
    [SerializeField] private PlayerStateManager pm;
    private void Start()
    {
        _sm = FindFirstObjectByType<ScoreManager>();
        pm = FindFirstObjectByType<PlayerStateManager>();
        interactText.text = "";
    }

    private void Update()
    {
        if (_sm.highScore >= scoreThreshold)
        {
            interactText.text = "Press " + pm.input.Player.Interact.GetBindingDisplayString() + " to escape";
        }
    }

    public override void OnInteract()
    {
        Debug.Log("Attempt to score threshold");
        if (_sm.highScore >= scoreThreshold)
        {
            Debug.Log("Attempt to change scene");
            SceneManager.LoadScene(nextLevel);
        }

    }
}