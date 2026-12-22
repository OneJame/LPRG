using UnityEngine;

public class Car1 : MonoBehaviour
{
    public WheelCollider wheelColliderLeftFront;
    public WheelCollider wheelColliderLeftBack;
    public WheelCollider wheelColliderRightFront;
    public WheelCollider wheelColliderRightBack;

    public Transform wheelLeftFront;
    public Transform wheelLeftBack;
    public Transform wheelRightFront;
    public Transform wheelRightBack;

    public float motorTorque = 100f;
    public float maxSteer = 20f;

    void FixedUpdate()
    {
        wheelColliderLeftBack.motorTorque = Input.GetAxis("vertical") * motorTorque;
        wheelColliderLeftBack.motorTorque = Input.GetAxis("vertical") * motorTorque;

    }

    void Update()
    {
        var pos = Vector3.zero;
        var rot = Quaternion.identity;

        wheelColliderLeftFront.GetWorldPose(out pos, out rot);
        wheelLeftFront.position = pos;
        wheelLeftFront.rotation = rot;

        wheelColliderRightFront.GetWorldPose(out pos, out rot);
        wheelRightFront.position = pos;
        wheelRightFront.rotation = rot;
    }
}
