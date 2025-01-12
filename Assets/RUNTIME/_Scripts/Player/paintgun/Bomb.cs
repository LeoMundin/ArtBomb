using System.Threading.Tasks;
using UnityEngine;

public class Bomb : MonoBehaviour {

    private bool isGhost;
    // makes delay changeable in unity
    [SerializeField] private float _delay = 4;
    // gives the ball velovity


    public void Init(Vector3 velocity, bool isGhost) 
    {
        this.isGhost = isGhost;
        // apply initial impule force to ball
        this.GetComponent<Rigidbody>().AddForce(velocity, ForceMode.Impulse);

        // Destroys the object in delay seconds
        Destroy (gameObject, _delay);
    }
    public void OnCollisionEnter(Collision col) 
    {
        if (col.gameObject.name == "Floor")
        {
            this.GetComponent<Rigidbody>( ).isKinematic = true;
            Expload();

        }
        // if the ball is ghost, ignore collision
        if (isGhost) return;
    }



    public virtual void Expload()
    {
        Debug.Log("Exploading");
    }



}