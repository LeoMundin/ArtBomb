using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class ScoreObject : MonoBehaviour
{
    [SerializeField] GameObject ScorePopUp;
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

        GameObject instatiatedObject = Instantiate(ScorePopUp, transform.position, Quaternion.identity);
        instatiatedObject.GetComponent<TextMeshPro>().text = "$" + _score;

        return score;
    }
}

