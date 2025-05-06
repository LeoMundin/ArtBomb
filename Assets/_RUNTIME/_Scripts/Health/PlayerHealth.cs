using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : Health
{

    [SerializeField] private string deathSceneName = "DEATH_SCENE";
    private GameObject healthText;
    private CameraController cc;

    public override void Awake()
    {
        base.Awake();
        healthText = GameObject.FindGameObjectWithTag("HealthText");

        cc = FindFirstObjectByType<CameraController>();
    }

    private void Update()
    {
        healthText.GetComponent<Text>().text = "Health: " + currentHealth;
    }

    public override void OnDie()
    {
        base.OnDie();

        SceneManager.LoadScene(deathSceneName);
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        AudioManager_.instance.PlayOneShot(FMODEvents.instance.PlayerHurt, gameObject.transform.position);
        cc.isShaking = true;
    }
}
