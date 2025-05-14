using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityCamHealth : Health{

    #region Variables

    [SerializeField] private string CAM_DISABLED_TAG = "CamDisabled";
    [SerializeField] private CameraDetection cameraDetection;
    [SerializeField] private MeshRenderer fovRenderer;

    #endregion

    public override void OnDie()
    {
        IncreaseHighScore();
        DisableCamera();

        // TODO : Add some sort of dead animation.

    }

    /// <summary>
    /// Sets the tag of the camera to "Disabled" and also disables all the cameras fov functionality.
    /// </summary>
    private void DisableCamera()
    {
        gameObject.layer = 19;
        gameObject.tag = CAM_DISABLED_TAG;
        cameraDetection.enabled = false;
        fovRenderer.enabled = false;
        StopAllCoroutines();
    }

    private void IncreaseHighScore()
    {
        ScoreManager scoreManager = GameManagerSingleton.Instance.gameObject.GetComponent<ScoreManager>();
        ScoreObject scoreObject = GetComponent<ScoreObject>();
        scoreManager.highScore = scoreObject.addScore(scoreManager.highScore);
    }

    public void cameraStun()
    {
        StartCoroutine(cameraStunDelay());
    }

    private IEnumerator cameraStunDelay()
    {
        gameObject.tag = CAM_DISABLED_TAG;
        cameraDetection.enabled = false;
        fovRenderer.enabled = false;

        yield return new WaitForSeconds(7.5f);

        gameObject.tag = "CamEnabled";
        cameraDetection.enabled = true;
        fovRenderer.enabled = true;
    }
}
