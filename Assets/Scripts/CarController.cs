using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class CarController : MonoBehaviour
{

    // Speed settings - editable in the Unity Inspector
    public float moveSpeed = 0f;
    public float force = 500f;
    public float topSpeed = 30f;
    public float DragSpeed = 0f;
    public float currentSpeed = 0f;
    private float previousSpeed = 0f;
    public int obstacleHits = 0;
    //public float torqueReductionRange = 10f;
    public float torqueReductionPercent = 0.5f;
    public float limiterPredictionTime = 0.15f;
    private float previousForwardSpeed = 0f;
    Vector2 movement;
    //Turning
    public float steeringSpeed = 60f;
    public float currentSteeringAngle = 0f;
    public float lowSpeedTurnAngle = 35f;
    public float highSpeedTurnAngle = 8f;
    public float steeringReductionSpeed = 25f;
    
    //Braking
    public float brakeForce = 3000f;
    public float coastBrakeForce = 100f;
    public bool isBraking = false;
    private PlayerInput input;
    public InputActionReference brakeAction;


    //Resetting
    public float resetHoldTime = 2f;
    public float resetProgress = 0f;
    public float resetHeight = 1.5f;

    private bool hasReset = false;
    private Transform resetPoint;

    //Wheel colliders
    public WheelCollider frontLeftWheel;
    public WheelCollider frontRightWheel;
    public WheelCollider rearLeftWheel;
    public WheelCollider rearRightWheel;



    // wheel models
    public Transform frontLeftModel;
    public Transform frontRightModel;
    public Transform rearLeftModel;
    public Transform rearRightModel;
    // Start is called once before the first frame update

    // Rigidbody Inspector properties:
    // Mass
    // Use Gravity
    // Linear Damping


    private Rigidbody rb;
    void Start()
    {
        Debug.Log("My awesome car is ready! Hello from MyCar");

        // GetComponent<Rigidbody>() finds the Rigidbody attached to
        // this GameObject (MyCar) and stores a reference to it in rb.
        rb = GetComponent<Rigidbody>();

        //rb.mass = 1200f;
        rb.useGravity = true;


        rb.centerOfMass = new Vector3(0f, -0.4f, 0f);
        //rb.AddForce(Vector3.right * force, ForceMode.Force);
        //rb.AddForce(Vector3.right * force, ForceMode.Impulse);
    }

    // Update is called once per frame

    void Update()
    {
        UpdateWheelVisuals();

        if (brakeAction != null && brakeAction.action != null)
        {
            isBraking = brakeAction.action.IsPressed();
        }

        if (Keyboard.current != null && Keyboard.current.rKey.isPressed)
        {
            if (!hasReset)
            {
                resetProgress += Time.deltaTime;

                if (resetProgress >= resetHoldTime)
                {
                    ResetCar();
                    hasReset = true;
                    resetProgress = resetHoldTime;
                }
            }
        }
        else
        {
            resetProgress = 0f;
            hasReset = false;
        }
    }


    void FixedUpdate()
    {
        MoveVehicle();
        TurnVehicle();
    }
    //for images reaction
    public Vector2 MovementInput => movement;
    //for audio reaction
    public float ThrottleInput => movement.y;
    void MoveVehicle()
    {
        //currentSpeed = rb.linearVelocity.magnitude;
        float verticalInput = movement.y;
        //float brakeInput = 1f;
        float motorTorque = 0f;

        //frontLeftWheel.brakeTorque = 0f;

        currentSpeed = rb.linearVelocity.magnitude * 2.23694f;

        float forwardSpeedMPH = Vector3.Dot(
            rb.linearVelocity,
            transform.forward
        ) * 2.23694f;

        float brake = 0f;

        if (isBraking)
        {
            // Player is pressing the brake.
            brake = brakeForce;
        }
        else if (Mathf.Abs(verticalInput) < 0.1f)
        {
            // Player released the accelerator.
            brake = coastBrakeForce;
        }
        else
        {
            // Player is accelerating.
            brake = 0f;
        }

        frontLeftWheel.brakeTorque = brake;
        frontRightWheel.brakeTorque = brake;
        rearLeftWheel.brakeTorque = brake;
        rearRightWheel.brakeTorque = brake;

        // Gradually reduce torque near top speed.


        // Measure acceleration in MPH per second.
        float acceleration = (
            forwardSpeedMPH - previousForwardSpeed
        ) / Time.fixedDeltaTime;

        previousForwardSpeed = forwardSpeedMPH;

        // Predict how quickly we're approaching top speed.
        // Only predict additional forward acceleration.
        float predictedSpeed = forwardSpeedMPH +
            Mathf.Max(0f, acceleration) * limiterPredictionTime;

        float reductionRange = Mathf.Max(
            topSpeed * torqueReductionPercent,
            0.01f
        );

        if (!isBraking)
        {
            if (verticalInput > 0f && forwardSpeedMPH < topSpeed)
            {
                float speedRemaining = topSpeed - predictedSpeed;

                float multiplier = Mathf.Clamp01(
                    speedRemaining / reductionRange
                );

                motorTorque = verticalInput * force * multiplier;
            }
            else if (verticalInput < 0f &&
                     forwardSpeedMPH > -topSpeed)
            {
                float speedRemaining = topSpeed + forwardSpeedMPH;

                float multiplier = Mathf.Clamp01(
                    speedRemaining / reductionRange
                );

                motorTorque = verticalInput * force * multiplier;
            }
        }






        rearLeftWheel.motorTorque = motorTorque;
        rearRightWheel.motorTorque = motorTorque;

        // Front wheels do not drive the car.
        frontLeftWheel.motorTorque = 0f;
        frontRightWheel.motorTorque = 0f;
        //rb.linearVelocity = rb.linearVelocity.normalized
        //tried to use addforce for movement but it didnt turn with the car
        if (rb.linearVelocity.magnitude < topSpeed)
        {
            //rb.AddForce(transform.right * verticalInput * moveSpeed, ForceMode.Acceleration);
        }
        //transform.Translate(new Vector3(verticalInput * moveSpeed * Time.deltaTime, 0, 0));

        if (verticalInput != 0)
        {
            Debug.Log("Vehicle is moving.");
        }
        previousSpeed = currentSpeed;
    }

    public void SetResetPoint(Transform newResetPoint)
    {
        resetPoint = newResetPoint;
    }


    void ResetCar()
    {
        if (resetPoint == null)
        {
            Debug.LogWarning("No reset point assigned!");
            return;
        }

        // Stop movement and spinning.
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Move to the last checkpoint or starting line.
        rb.position = resetPoint.position
                    + Vector3.up * resetHeight;

        // Face the same direction as the checkpoint.
        Vector3 forward = Vector3.ProjectOnPlane(
            resetPoint.forward,
            Vector3.up
        );

        if (forward.sqrMagnitude < 0.001f)
        {
            forward = Vector3.forward;
        }

        rb.rotation = Quaternion.LookRotation(
            forward.normalized,
            Vector3.up
        );

        // Reset steering.
        currentSteeringAngle = 0f;

        frontLeftWheel.steerAngle = 0f;
        frontRightWheel.steerAngle = 0f;

        Debug.Log("Car returned to last checkpoint!");
    }


    void TurnVehicle()
    {
        float horizontalInput = movement.x;

        // Get the car's current speed in meters per second.
        float speed = rb.linearVelocity.magnitude;

        // Convert speed into a value between 0 and 1.
        float speedPercent = Mathf.Clamp01(speed / steeringReductionSpeed);

        // Calculate the maximum steering angle based on speed.
        float adjustedTurnAngle = Mathf.Lerp(lowSpeedTurnAngle, highSpeedTurnAngle, speedPercent);

        // Calculate the target steering angle.
        float targetSteeringAngle = horizontalInput * adjustedTurnAngle;

        // Gradually move toward the target angle.
        currentSteeringAngle = Mathf.MoveTowards(currentSteeringAngle, targetSteeringAngle, steeringSpeed * Time.fixedDeltaTime);

        // Apply steering to the front wheels.
        frontLeftWheel.steerAngle = currentSteeringAngle;
        frontRightWheel.steerAngle = currentSteeringAngle;

    }

    void UpdateWheelVisuals()
    {
        UpdateSingleWheel(frontLeftWheel, frontLeftModel);
        UpdateSingleWheel(frontRightWheel, frontRightModel);
        UpdateSingleWheel(rearLeftWheel, rearLeftModel);
        UpdateSingleWheel(rearRightWheel, rearRightModel);
    }

    void UpdateSingleWheel(
        WheelCollider wheelCollider,
        Transform wheelModel)
    {
        if (wheelCollider == null || wheelModel == null)
            return;

        Vector3 position;
        Quaternion rotation;

        wheelCollider.GetWorldPose(out position, out rotation);

        wheelModel.position = position;
        wheelModel.rotation = rotation;
    }


       
    public void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }
}
