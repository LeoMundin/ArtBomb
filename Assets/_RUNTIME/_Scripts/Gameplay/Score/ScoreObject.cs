using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class ScoreObject : MonoBehaviour
{
    [SerializeField] private GameObject ScorePopUp;
    [SerializeField] private int SCORE_VALUE;

    private List<Marker> playerspots;
    private GameObject visuals;

    /// <summary>
    /// Increments the highscore by the value of the ScoreObject.
    /// </summary>
    /// <param name="currentHighScore"> The value which needs to be increased. </param>
    /// <returns> Returns the increased score value. </returns>
    public int addScore(int currentHighScore)
    {
        // adds the scoreValues to score
        currentHighScore += SCORE_VALUE;

        // Spawns pop up for the value of score added
        GameObject instatiatedObject = Instantiate(ScorePopUp, transform.position, Quaternion.identity);
        instatiatedObject.GetComponent<TextMeshPro>().text = "$" + SCORE_VALUE;

        return currentHighScore;
    }

    private void Awake()
    {
        playerspots = new List<Marker>(GetComponentsInChildren<Marker>());
    }
    private void OnMouseOver()
    {
        if(GetComponent<Health>().currentHealth > 0)
        {
            foreach (Marker marker in playerspots)
            {
                visuals = marker.transform.GetChild(0).gameObject;
                visuals.SetActive(true);
            }
        }  
    }

    private void OnMouseExit()
    {
        foreach (Marker marker in playerspots)
        {
            visuals = marker.transform.GetChild(0).gameObject;
            visuals.SetActive(false);
        }
    }
}

