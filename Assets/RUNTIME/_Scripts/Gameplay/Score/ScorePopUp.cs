using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScorePopUp : MonoBehaviour
{
    GameObject player;
    Vector3 startPos;
    Vector3 targetPos;
    float startTime;
    float journeyLength;
    int heightIncrease = 3;
    TextMeshPro txtComponent;
    [SerializeField] float animSpeed = 1f; //Controls speed at which the pop up rises - O

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        txtComponent = GetComponent<TextMeshPro>();
        
        transform.position = new Vector3(transform.position.x, player.transform.position.y, transform.position.z);
        transform.rotation = Quaternion.LookRotation(transform.position - player.transform.position);
        transform.position = new Vector3(transform.position.x, player.transform.position.y + heightIncrease, transform.position.z) + Vector3.back; //These 3 transforms are necessary for the positioning of the score pop up - O
        
        targetPos = new Vector3(transform.position.x, transform.position.y + 2f, transform.position.z);
        startPos = transform.position;
        startTime = Time.time;
        journeyLength = Vector3.Distance(startPos, targetPos); //Initialisation for variables used in the MoveUpAndFade function - O
    }

    private void Update()
    {
        MoveUpAndFade();

        if(txtComponent.alpha == 0)
        {
            Destroy(gameObject);
        }
    }

    private void MoveUpAndFade()
    {
        float distCovered = (Time.time - startTime) * animSpeed;
        float fractionOfJourney = distCovered / journeyLength;

        transform.position = Vector3.Lerp(startPos, targetPos, fractionOfJourney);

        txtComponent.alpha = 1 - fractionOfJourney;
    }
}
