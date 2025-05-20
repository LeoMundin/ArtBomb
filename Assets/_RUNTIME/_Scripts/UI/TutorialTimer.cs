using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialTimer : MonoBehaviour
{

    void Start()
    {
        StartCoroutine(forceWait());

    }

    private void OnEnable()
    {
        StartCoroutine(forceWait());
    }

    public IEnumerator forceWait()
    {
        yield return new WaitForSecondsRealtime(4);

        GetComponent<Image>().enabled = true;
        GetComponent<Button>().enabled = true;
    }
}
