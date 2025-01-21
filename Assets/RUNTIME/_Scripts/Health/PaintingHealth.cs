using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PaintingHealth : Health
{
    /// <summary>
    ///  When the painting is destroyed, it gets a reference to the highscore and adds the value of the score to it.
    /// </summary>
    public override void OnDie()
    {
        base.OnDie();

        ScoreManager scoreManager = GameManagerSingleton.Instance.gameObject.GetComponent<ScoreManager>();
        ScoreObject scoreObject = GetComponent<ScoreObject>();

        scoreManager.highScore = scoreObject.addScore(scoreManager.highScore);

        Debug.Log("Added Score");
    }
}
