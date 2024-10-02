using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class paintAngle : MonoBehaviour
{
    private Scene _simulationScene;
    private PhysicsScene _physicsScene;


    void CreatePhysicsScene() 
    {
        _simulationScene = SceneManager.CreateScene("Simulation", new CreateSceneParameters(LocalPhysicsMode.Physics3D));
        _physicsScene = _simulationScene.GetPhysicsScene();


    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
