using System.Threading.Tasks;
using UnityEngine;

public class Bomb : MonoBehaviour {

    private bool isGhost;
    // makes delay changeable in unity
    [SerializeField] private float _delay = 8;
    // gives the ball velovity


    public void Init(Vector3 velocity, bool isGhost) 
    {
        this.isGhost = isGhost;
        // apply initial impule force to ball
        this.GetComponent<Rigidbody>().AddForce(velocity, ForceMode.Impulse);

        // Destroys the object in delay seconds
        Destroy (gameObject, _delay);
    }
    public virtual void OnCollisionEnter(Collision collision) 
    {
        if (collision.gameObject.tag == "Floor")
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