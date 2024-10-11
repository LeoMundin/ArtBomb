using System.Collections;
using System.Collections.Generic;
using UnityEditor.Compilation;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private int pointsToAdd;
    [SerializeField] private int previousScore;
    [SerializeField] private int updatedScore;

    //Adds the set value on the object to the highscore and saves it locally
    //Value must be set in the inspector currently
    //Highscore will persist between loads both in and out of editor
    void AddScore()
    {
        updatedScore = pointsToAdd + previousScore;
        PlayerPrefs.SetInt("highscore", updatedScore);
        previousScore = updatedScore;
        Debug.Log("Updated Score");
    }

    //Deletes the saved score, resetting it to 0
    void ClearScore()
    {
        PlayerPrefs.DeleteKey("highscore");
        updatedScore = 0;
        previousScore = 0;
        Debug.Log("Score Cleared");
    }

    private void Start()
    {
        previousScore = PlayerPrefs.GetInt("highscore");
    }

    private void Update()
    {
        if(Input.GetKeyDown("="))
        {
            ClearScore();
        }

        if(Input.GetKeyDown("space"))
        {
            AddScore();
        }
    }

}
