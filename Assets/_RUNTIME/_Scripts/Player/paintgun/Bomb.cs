using System.Threading.Tasks;
using UnityEngine;

public class Bomb : MonoBehaviour 
{


    // Says whether the onject is simulating or not
    private bool isGhost;
    private Collision currentCollisionInfo;

    protected GameObject activeRangeIndicator;
    protected float rangeIndicatorScale = 1f;

    [SerializeField] private GameObject rangeIndicatorPrefab;
    [SerializeField] private float _delay = 8;

    public void Init(Vector3 velocity, bool isGhost) 
    {

        this.isGhost = isGhost;

        activeRangeIndicator = Instantiate(rangeIndicatorPrefab,transform.position,Quaternion.identity);
        activeRangeIndicator.transform.localScale = new Vector3(rangeIndicatorScale, rangeIndicatorScale, rangeIndicatorScale);

        // apply initial impule force to ball
        this.GetComponent<Rigidbody>().AddForce(velocity, ForceMode.Impulse);

        // Destroys the object in delay seconds
        Destroy (gameObject, _delay);
    }


    public virtual void OnCollisionEnter(Collision collision) 
    {


        if (collision.gameObject.tag == "Floor")
        {
            Debug.Log("Hit Floor");
            activeRangeIndicator.transform.position = collision.contacts[0].point;
            
            this.GetComponent<Rigidbody>( ).isKinematic = true;
            if (isGhost) return;

            Expload();

        }

    }


    public virtual void Expload()
    {
        Destroy(activeRangeIndicator);
        Debug.Log("Exploading");
    }

    private void OnDestroy()
    {
        Destroy(activeRangeIndicator,  Time.deltaTime * 3f);
    }


}