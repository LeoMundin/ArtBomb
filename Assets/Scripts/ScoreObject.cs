using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ScoreObject : MonoBehaviour
{ 
    static int scoreValue;
    [SerializeField] private int _score = 5;

    private void Awake()
    {
        scoreValue = _score;
        
    }

    public static int addScore(int score)
    {
        // adds the scoreValuse to score
        score += scoreValue;
        return score;
    }



}

