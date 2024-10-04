using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Projection : MonoBehaviour
{
    private Scene _simulationScene;
    private PhysicsScene _physicsScene;
    [SerializeField] private Transform _obstaclesParent;
    void CreatePhysicsScene() 
    {
        _simulationScene = SceneManager.CreateScene("Simulation", new CreateSceneParameters(LocalPhysicsMode.Physics3D));
        _physicsScene = _simulationScene.GetPhysicsScene();

        foreach (Transform obj in _obstaclesParent) 
        {
            var ghostObj = Instantiate(obj.gameObject,obj.transform.position,obj.rotation);
            SceneManager.MoveGameObjectsToScene(ghostObj, _simulationScene);
        }


    }

    void Update()
    {
        
    }
}
