using UnityEngine;
using UnityEngine.InputSystem;

public class HookGrabber : MonoBehaviour
{

    public InputActionProperty rightPrimaryButton;
    public Transform hookTransform;

    private GameObject objectToGrab;
    private FixedJoint grabJoint;

    public float grabRadius = 1.5f;


    void Update()
    {
        if (rightPrimaryButton.action.WasPressedThisFrame())
        {
            Debug.Log("pressed right controller primary key (tried to grab)");
            if (grabJoint == null)
            {
                GameObject nearest = FindNearestGrabbable();
                if (nearest != null)
                {
                    GrabObject(nearest);
                }
            }
            else
            {
                ReleaseObject();
            }
        }
    }

    void GrabObject(GameObject obj)
    {
        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            grabJoint = hookTransform.gameObject.AddComponent<FixedJoint>();
            grabJoint.connectedBody = rb;
        }
    }

    void ReleaseObject()
    {
        if (grabJoint != null)
        {
            grabJoint.connectedBody = null;
            Destroy(grabJoint);
            grabJoint = null;
        }
    }

    GameObject FindNearestGrabbable()
    {
        GameObject[] grabbables = GameObject.FindGameObjectsWithTag("Grabbable");
        GameObject nearest = null;
        float minDist = float.MaxValue;

        foreach (GameObject obj in grabbables)
        {
            float dist = Vector3.Distance(hookTransform.position, obj.transform.position);
            if (dist < grabRadius && dist < minDist)
            {
                minDist = dist;
                nearest = obj;
            }
        }

        return nearest;
    }
}
