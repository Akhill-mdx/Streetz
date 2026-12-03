using UnityEngine;

public class BallPhysics : MonoBehaviour
{

    public float damping = 1.0f;

    public int MaxBounces = 2;

    public float lifeTime = 5f;

    private Rigidbody currentBody;

    private int BounceCount = 0;

    private float timeToDie;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentBody = GetComponent<Rigidbody>();
        timeToDie = Time.time + lifeTime;
    }

    // Update is called once per frame
     public void Update()
    {
        if (BounceCount >= MaxBounces)
        {
            currentBody.linearVelocity = Vector3.zero; 
        }

        if(currentBody.linearVelocity == Vector3.zero)
        {
       
            Debug.Log("Stopped");
        }

        if(timeToDie < Time.time)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        BounceCount++;
        Debug.Log("Bounce Count: " + BounceCount);
    }

}
