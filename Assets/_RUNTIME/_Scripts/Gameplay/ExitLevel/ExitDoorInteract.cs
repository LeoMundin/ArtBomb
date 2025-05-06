using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoorInteract : InteractBase
{
    [HideInInspector] public ScoreManager _sm;
    [SerializeField] private int scoreThreshold;
    [SerializeField] private string nextLevel;
    private void Awake()
    {
        _sm = FindFirstObjectByType<ScoreManager>();
    }

    public override void OnInteract()
    {
        Debug.Log("Attempt to score threshold");
        if (_sm.highScore >= scoreThreshold)
        {
            Debug.Log("Attempt to change scene");
            SceneManager.LoadScene(nextLevel);
            AudioManager_.instance.PlayOneShot(FMODEvents.instance.Door, gameObject.transform.position);
        }

    }
}
