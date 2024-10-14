using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnTriggerAnimate : MonoBehaviour
{
    [SerializeField] private Animator textAnimator;
    [SerializeField] private GameObject objectToDestroy; 
    [SerializeField] private float animationDelay; 
    [SerializeField] private GameObject nextBox;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Started Animation");
            textAnimator.SetBool("StartAnimation", true);

            StartCoroutine(EnableNextBoxAndDestroy());
        }
    }

    private IEnumerator EnableNextBoxAndDestroy()
    {
        yield return new WaitForSeconds(animationDelay); 
        nextBox.SetActive(true); 
        Debug.Log("Set active True");

        Destroy(objectToDestroy); 
    }
}


