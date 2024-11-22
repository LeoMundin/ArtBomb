using System.Threading.Tasks;
using UnityEngine;

public class Ball : MonoBehaviour {
    [SerializeField] private Rigidbody _rb;
    private bool isGhost;
    // makes delay changeable in unity
    [SerializeField] private float _delay = 4;

    Rigidbody m_Rigidbody;
    // gives the ball velovity
    public void Init(Vector3 velocity, bool isGhost) 
    {
        this.isGhost = isGhost;
        // apply initial impule force to ball
        _rb.AddForce(velocity, ForceMode.Impulse);

        // Destroys the object in delay seconds
        Destroy (gameObject, _delay);
    }
    public void OnCollisionEnter(Collision col) 
    {
        if (col.gameObject.name == "Floor")
        {
            this.GetComponent<Rigidbody>( ).isKinematic = true;
        }
        // if the ball is ghost, ignore collision
        if (isGhost) return;
    }
}