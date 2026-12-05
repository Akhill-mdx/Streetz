using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

public class BallShooting : MonoBehaviour 
{
    public TrajectoryLineController trajectoryLineController;
    public GameObject ballPrefab;
    public float throwForce = 100.0f;
    public float speed = 1.0f;
    private Rigidbody currentBallRigidBody;
    public GameObject currentBall;
    public BallPhysics ballPhysics;
    public BallScoreManager ballScoreManager;
    public Vector3 LandingOffSet;

    void Start() 
    {


    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Space has been pressed;");
            Debug.Log("Direction: " + trajectoryLineController.lineDirection);

            if (trajectoryLineController.isTrajectoryLineMovementLocked && trajectoryLineController.isTrajectoryLineLengthLocked && trajectoryLineController.isTrajectoryLineVisible && currentBall == null)
            {

                currentBall = Instantiate(ballPrefab, transform.position, Quaternion.identity);
                currentBallRigidBody = currentBall.GetComponent<Rigidbody>();
                currentBallRigidBody.AddRelativeForce(trajectoryLineController.lineDirection * trajectoryLineController.lineLength * throwForce, ForceMode.Impulse);
                trajectoryLineController.isTrajectoryLineMovementLocked = false;
                trajectoryLineController.isTrajectoryLineLengthLocked = false;
                trajectoryLineController.isTrajectoryLineVisible = false;

                if (ballScoreManager != null)
                {
                    ballScoreManager.AddShot();
                }
            }




        }
        TeleportToBall();
    } 

    private void TeleportToBall()
    {
        if (currentBall == null)
            return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("F Pressed! Ball velocity: " + currentBallRigidBody.linearVelocity);
            if (Mathf.Abs(currentBallRigidBody.linearVelocity.x) < 0.5f && 
                Mathf.Abs(currentBallRigidBody.linearVelocity.y) < 0.5f && 
                Mathf.Abs(currentBallRigidBody.linearVelocity.z) < 0.5f)
            {
                transform.position = currentBall.transform.position + LandingOffSet;
                Debug.Log("Teleported to ball position: " + transform.position);

                Destroy(currentBall);
                currentBall = null;

            }
            else
            {
                Debug.Log("Cannot teleport: Ball is still moving too fast!");
            }


        }

    }



}
