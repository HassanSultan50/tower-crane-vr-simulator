using UnityEngine;

public class MenuFollowController : MonoBehaviour
{
    [Tooltip("Transform of the left hand/controller")]
    public Transform leftControllerTransform;

    [Tooltip("Offset from the controller")]
    public Vector3 offset = new Vector3(0, 0.1f, 0);

    void Update()
    {
        if (leftControllerTransform != null)
        {
            transform.position = leftControllerTransform.position + leftControllerTransform.TransformVector(offset);
            transform.rotation = leftControllerTransform.rotation;
        }
    }
}
