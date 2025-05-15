using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : Health
{
    private CameraController cc;
    [SerializeField] Image _playerHealth;
    SceneController sc;
    [SerializeField] Texture2D defaultCursor;

    public override void Awake()
    {
        base.Awake();

        cc = FindFirstObjectByType<CameraController>();
        sc = FindFirstObjectByType<SceneController>();
    }

    private void Update()
    {
         _playerHealth.fillAmount = currentHealth;
    }

    public override void OnDie()
    {
        base.OnDie();
        Cursor.SetCursor(defaultCursor, Vector2.zero, CursorMode.Auto);

        sc.loadDeathScene();
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        AudioManager_.instance.PlayOneShot(FMODEvents.instance.PlayerHurt, gameObject.transform.position);
        cc.isShaking = true;
    }
}
