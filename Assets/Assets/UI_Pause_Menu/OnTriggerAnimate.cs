using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnTriggerAnimate : MonoBehaviour
{
    [SerializeField] private Animator textAnimator;
    [SerializeField] private GameObject GameObject;
    [SerializeField] private float delay;
    [SerializeField] private GameObject nextBox;

    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.tag == "Player") 
        {
            Debug.Log("Started Animation");
            textAnimator.SetBool("StartAnimation", true);

            Destroy(GameObject, delay);
            StartCoroutine(EnableOnDelay(delay)); 
        }
    }

    private IEnumerator EnableOnDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        nextBox.SetActive(true);
    }
}


