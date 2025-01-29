using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private Text scoreUI;
    // Sets the score to 0
    public int highScore = 0;
    private void LateUpdate()
    {
        // Updates UI
        scoreUI.text = "Estimated Damages: $" + highScore.ToString();
    }
}
