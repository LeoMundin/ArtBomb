using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnTriggerAnimate : MonoBehaviour
{
    [SerializeField] private Animator textAnimator;
    [SerializeField] private GameObject GameObject;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Started Animation");
        if (other.CompareTag("Player")) 
        {
            textAnimator.SetBool("StartAnimation", true);
            StartCoroutine(DestroyAfterDelay(5f)); 
        }
    }

    private IEnumerator DestroyAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay); 
        Destroy(GameObject); 
    }
}


