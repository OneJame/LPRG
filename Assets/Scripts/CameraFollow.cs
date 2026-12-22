using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    public Transform Target;

    public Vector3 offset;
    public Vector3 eulerRotation;
    public float damper;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       transform.eulerAngles = eulerRotation; 
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (Target == null)
            return;
        
        Vector3 desiredPosition = Target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, damper * Time.deltaTime);

        transform.LookAt(Target);
    }
}
