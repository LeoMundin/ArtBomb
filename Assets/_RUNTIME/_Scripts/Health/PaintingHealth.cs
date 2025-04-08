using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PaintingHealth : Health
{

    [SerializeField] private string DEFACED_PAINTING_TAG = "DefacedPainting";

    /// <summary>
    ///  When the painting is destroyed, it gets a reference to the highscore and adds the value of the score to it.
    /// </summary>
    public override void OnDie()
    {

        IncreaseHighScore();
        gameObject.layer = 19;
        gameObject.tag = DEFACED_PAINTING_TAG;

        Debug.Log("Added Score");
    }

    private void IncreaseHighScore()
    {
        ScoreManager scoreManager = GameManagerSingleton.Instance.gameObject.GetComponent<ScoreManager>();
        ScoreObject scoreObject = GetComponent<ScoreObject>();
        scoreManager.highScore = scoreObject.addScore(scoreManager.highScore);
    }
}
