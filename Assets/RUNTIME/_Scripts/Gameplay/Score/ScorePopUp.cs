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
    [SerializeField] int heightIncrease;
    [SerializeField] float animSpeed = 1f;


    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        transform.position = new Vector3(transform.position.x, player.transform.position.y, transform.position.z);
        transform.rotation = Quaternion.LookRotation(transform.position - player.transform.position);
        transform.position = new Vector3(transform.position.x, player.transform.position.y + heightIncrease, transform.position.z) + Vector3.back;
        
        targetPos = new Vector3(transform.position.x, transform.position.y + 2f, transform.position.z);
        startPos = transform.position;
        startTime = Time.time;
        journeyLength = Vector3.Distance(startPos, targetPos);
    }

    private void Update()
    {
        MoveUpAndFade();
    }

    private void MoveUpAndFade()
    {
        float distCovered = (Time.time - startTime) * animSpeed;

        float fractionOfJourney = distCovered / journeyLength;

        transform.position = Vector3.Lerp(startPos, targetPos, fractionOfJourney);

        TextMeshPro txtComponent = GetComponent<TextMeshPro>();
    }
}
