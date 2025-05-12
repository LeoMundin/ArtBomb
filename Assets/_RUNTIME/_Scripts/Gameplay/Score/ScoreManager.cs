using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private Text scoreUI;
    [SerializeField] Image _estimatedDamages;
    private int levelThreshold;
    // Sets the score to 0
    public int highScore = 0;

 
    
    private void LateUpdate()
    {
        // Updates UI
        scoreUI.text = "" + highScore.ToString();
        //Attempts to gradually change the score text colour as score increases
        float scorePercent = highScore / levelThreshold;
        if (scorePercent > 1)
        {
            scorePercent = 1;
        }

        scoreUI.color = new Color(1 - scorePercent, scorePercent, 0, 1);
    }

    private void Awake()
    {
        //Score threshold is stored as the name of a game object within the level scene
        levelThreshold = int.Parse(GameObject.FindGameObjectWithTag("ThresholdObject").name);
    }
}
