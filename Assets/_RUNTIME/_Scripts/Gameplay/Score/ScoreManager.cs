using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private Text scoreUI;
    [SerializeField] Slider _estimatedDamages;
    [SerializeField] Sprite thresholdReachedBar;
    [SerializeField] Image damageBar;
    private int levelThreshold;
    // Sets the score to 0
    public int highScore = 0;
    public int totalLevelScore;
    private float scorePercent;
    private bool DingDamages = false;

    private void LateUpdate()
    {
        // Updates UI
        scoreUI.text = highScore.ToString();

        //Attempts to gradually change the score text colour as score increases
        scorePercent = highScore / levelThreshold;
        if (scorePercent >= 1)
        {
            scorePercent = 1;
            changeBarColour();
            if (DingDamages == false)
            {
                Debug.Log("Ding");
                AudioManager_.instance.PlayOneShot(FMODEvents.instance.Ding, transform.position);
                DingDamages = true;
            }
        }

        _estimatedDamages.value = highScore;

    }

    private void changeBarColour()
    {
        damageBar.color = Color.white;
        damageBar.sprite = thresholdReachedBar;
    }

    private void Awake()
    {
        //Score threshold is stored as the name of a game object within the level scene
        levelThreshold = int.Parse(GameObject.FindGameObjectWithTag("ThresholdObject").name);
    }
}
