using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ScoreObject : MonoBehaviour
{ 
    static int scoreValue;
    [SerializeField] private int _score;

    private void Awake()
    {
        scoreValue = _score;
    }

    public int addScore(int score)
    {
        // adds the scoreValues to score
        score += scoreValue;
        return score;
    }



}

