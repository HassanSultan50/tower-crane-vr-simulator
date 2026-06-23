using UnityEngine;

public class ResettablePhysicsObject : MonoBehaviour
{
    private Vector3 initialPosition;
    private Quaternion initialRotation;

    private Rigidbody rb;

    void Start()
    {
        Debug.Log("rigid body information saver");
        rb = GetComponent<Rigidbody>();
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    public void ResetPhysicsObject()
    {
        Debug.Log("resetting this object");
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.transform.position = initialPosition;
        rb.transform.rotation = initialRotation;
        //rb.Sleep(); // optional: makes the object stop simulating until acted upon
    }
}