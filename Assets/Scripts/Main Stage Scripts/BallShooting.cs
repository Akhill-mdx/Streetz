using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallShooting : MonoBehaviour 
{
    public TrajectoryLineController trajectoryLineController;
    public GameObject ballObject;
    public float throwForce = 100.0f;
    public float speed = 1.0f;
    private Rigidbody Rigidbody;
    private GameObject ballInstance;
    public BallPhysics ballPhysics;
    public BallScoreManager ballScoreManager;

    void Start() 
    {


    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Space has been pressed;");
            Debug.Log("Direction: " + trajectoryLineController.lineDirection);

            if (trajectoryLineController.isTrajectoryLineMovementLocked && trajectoryLineController.isTrajectoryLineLengthLocked && trajectoryLineController.isTrajectoryLineVisible)
            {

                ballInstance = Instantiate(ballObject, transform.position, Quaternion.identity);
                Rigidbody rigidbody = ballInstance.GetComponent<Rigidbody>();

                rigidbody.AddRelativeForce(trajectoryLineController.lineDirection * trajectoryLineController.lineLength * throwForce, ForceMode.Impulse);
                trajectoryLineController.isTrajectoryLineMovementLocked = false;
                trajectoryLineController.isTrajectoryLineLengthLocked = false;
                trajectoryLineController.isTrajectoryLineVisible = false;
            }

        }
        if (ballScoreManager != null)
        {
            ballScoreManager.AddShot();
        }
    }

}
