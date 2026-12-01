using UnityEngine;

public class BallPhysics : MonoBehaviour
{

    public float damping = 1.0f;
    public int Bounces;
    public GameObject ballObject;
    public BallShooting ballShooting;

    private Rigidbody rb;
    private int BounceCount = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>(); 
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (BounceCount > Bounces)
        {
            rb.linearVelocity = Vector3.zero;
            
        }

        if(rb.linearVelocity == Vector3.zero)
        {
            //signal to the controller to swap the ball out with the controll ball      
            Debug.Log("Stopped");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        BounceCount++;
        Debug.Log("Bounce Count: " + BounceCount);
    }

}
