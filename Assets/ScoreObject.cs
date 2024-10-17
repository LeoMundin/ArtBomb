using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreObject : MonoBehaviour
{ 
    static int scoreValue = 5;

    public static int addScore(int score)
    {
        score += scoreValue;
        return score;
    }



}

