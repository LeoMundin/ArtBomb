using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScorePopUp : MonoBehaviour
{
    GameObject player;
    [SerializeField] int heightIncrease;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        transform.position = new Vector3(transform.position.x, player.transform.position.y, transform.position.z);
        transform.rotation = Quaternion.LookRotation(transform.position - player.transform.position);
        transform.position = new Vector3(transform.position.x, player.transform.position.y + heightIncrease, transform.position.z) + Vector3.back;
    }
}
