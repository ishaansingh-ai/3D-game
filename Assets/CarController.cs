
using UnityEngine;

public class CarController : MonoBehaviour
{
    private float horizontalInput;
    private float verticalInput;
    private float steerAngle;
    private bool isBreaking;

    public bool isActive = false; // ⭐ NEW LINE

    public WheelCollider FrontLeftWheel;
    public WheelCollider FrontRightWheel;
    public WheelCollider RearLeftWheel;
    public WheelCollider RearRightWheel;

    public Transform FrontLeftWheelT;
    public Transform FrontRightWheelT;
    public Transform RearLeftWheelT;
    public Transform RearRightWheelT;

    public float maxSteeringAngle = 30f;
    public float motorForce = 50f;
    public float brakeForce = 0f;

    private void FixedUpdate()
    {
        if (!isActive)
        {
            ApplyBrakes(); // ⭐ keeps inactive cars stable
            return;
        }

        GetInput();
        HandleMotor();
        HandleSteering();
        UpdateWheels();
    }

    private void GetInput()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        isBreaking = Input.GetKey(KeyCode.Space);
    }

    private void HandleSteering()
    {
        steerAngle = maxSteeringAngle * horizontalInput;
        FrontLeftWheel.steerAngle = steerAngle;
        FrontRightWheel.steerAngle = steerAngle;
    }

    private void HandleMotor()
    {
        FrontLeftWheel.motorTorque = verticalInput * motorForce;
        FrontRightWheel.motorTorque = verticalInput * motorForce;

        brakeForce = isBreaking ? 3000f : 0f;

        FrontLeftWheel.brakeTorque = brakeForce;
        FrontRightWheel.brakeTorque = brakeForce;
        RearLeftWheel.brakeTorque = brakeForce;
        RearRightWheel.brakeTorque = brakeForce;
    }

    private void ApplyBrakes()
    {
        FrontLeftWheel.motorTorque = 0;
        FrontRightWheel.motorTorque = 0;

        FrontLeftWheel.brakeTorque = 3000f;
        FrontRightWheel.brakeTorque = 3000f;
        RearLeftWheel.brakeTorque = 3000f;
        RearRightWheel.brakeTorque = 3000f;
    }

    private void UpdateWheels()
    {
        UpdateWheelPos(FrontLeftWheel, FrontLeftWheelT);
        UpdateWheelPos(FrontRightWheel, FrontRightWheelT);
        UpdateWheelPos(RearLeftWheel, RearLeftWheelT);
        UpdateWheelPos(RearRightWheel, RearRightWheelT);
    }

    private void UpdateWheelPos(WheelCollider wheelCollider, Transform trans)
    {
        Vector3 pos;
        Quaternion rot;
        wheelCollider.GetWorldPose(out pos, out rot);
        trans.rotation = rot;
        trans.position = pos;
    }
}