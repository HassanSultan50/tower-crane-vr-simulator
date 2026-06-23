using UnityEngine;

public class HookString : MonoBehaviour
{
    public GameObject hook;
    public GameObject craneArmPoint;
    LineRenderer lineRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetupHook();
        SetupLine();
    }

    void Update()
    {
        lineRenderer.SetPosition(0, craneArmPoint.transform.position);
        lineRenderer.SetPosition(1, hook.transform.position);
    }


    void SetupHook()
    {
        Rigidbody hookRb = hook.GetComponent<Rigidbody>();
        if (hookRb == null) hookRb = hook.AddComponent<Rigidbody>();

        SpringJoint springJoint = hook.AddComponent<SpringJoint>();
        springJoint.connectedBody = craneArmPoint.GetComponent<Rigidbody>(); // Or null if static point

        springJoint.spring = 50f;      // Stiffness of the string
        springJoint.damper = 5f;       // Damping to reduce oscillation
        springJoint.maxDistance = 2f;  // Length of the string
    }
    void SetupLine()
    {
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.black;
        lineRenderer.endColor = Color.black;
    }   
}
