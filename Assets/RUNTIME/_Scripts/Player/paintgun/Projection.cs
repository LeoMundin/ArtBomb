using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Projection : MonoBehaviour {

    [SerializeField] public LineRenderer line;
    [SerializeField] private int _maxPhysicsFrameIterations = 100;
    [SerializeField] private Transform obstaclesParent;

    private Scene simulationScene;
    private PhysicsScene physicsScene;
    private readonly Dictionary<Transform, Transform> spawnedObjects = new Dictionary<Transform, Transform>();
    private void Start() {
       
        CreatePhysicsScene();
    }
    private void CreatePhysicsScene() 
    {
        // create a new scene for simulation with 3D physics
        simulationScene = SceneManager.CreateScene("Simulation", new CreateSceneParameters(LocalPhysicsMode.Physics3D));
        physicsScene = simulationScene.GetPhysicsScene();

        // iterate through each object in the obstacles parent
        foreach (Transform obj in obstaclesParent) 
        {
            // instantiate a ghost object that will not be visible
            var ghostObj = Instantiate(obj.gameObject, obj.position, obj.rotation);
            // disable the renderer
            ghostObj.GetComponent<Renderer>().enabled = false;
            SceneManager.MoveGameObjectToScene(ghostObj, simulationScene);
            // if the original object is not static, add the ghost object to the dictionary
            if (!ghostObj.isStatic) spawnedObjects.Add(obj, ghostObj.transform);
            Debug.Log(obj.gameObject.name);
        }
    }
    private void Update() 
    {

        //if (spawnedObjects != null) 
        //{
        //    foreach (var item in spawnedObjects)
        //    {
        //        item.Value.position = item.Key.position;
        //        item.Value.rotation = item.Key.rotation;
        //    }
        //}
   
    }
    public void SimulateTrajectory(GameObject ballPrefab, Vector3 pos, Vector3 velocity) 
    {



        // instantiate a ghost object for the ball at the right position
        var ghostObj = Instantiate(ballPrefab, pos, Quaternion.identity);
        // moves the ball to simulation scene
        SceneManager.MoveGameObjectToScene(ghostObj.gameObject, simulationScene);

        // gives the ball velocity
        ghostObj.GetComponent<Bomb>().Init(velocity, true);

        line.positionCount = _maxPhysicsFrameIterations;

        // simulate the trajectory for the specified number of iterations
        for (var i = 0; i < _maxPhysicsFrameIterations; i++) 
        {
            // simulate physics scene for the current frame
            physicsScene.Simulate(Time.fixedDeltaTime);
            // record the position of the ghost object for the trajectory line
            line.SetPosition(i, ghostObj.transform.position);
        }
        // after the simulation destroy the ghost object
        Destroy(ghostObj.gameObject);
    }
}