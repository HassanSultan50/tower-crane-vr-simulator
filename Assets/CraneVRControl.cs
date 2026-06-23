using UnityEngine;
using UnityEngine.InputSystem;

public class CraneVRControl : MonoBehaviour
{
    public Transform trolley;
    public Transform hookBase;
    public float rotateSpeed = 30f;
    public float hookSpeed = 0.1f;

    public float ropeSpeed = 1f;

    /*     public Transform hookPoint;
        public Transform attachPoint;

        public Transform rope; */


    public InputActionProperty leftJoystickAction;   // Primary2DAxis (vasen ohjain)
    public InputActionProperty rightJoystickAction;  // Primary2DAxis (oikea ohjain)

    float stringLength = 2;
    public SpringJoint springJoint;

    void Update()
    {

        Vector2 leftJoy = leftJoystickAction.action.ReadValue<Vector2>();
        Vector2 rightJoy = rightJoystickAction.action.ReadValue<Vector2>();

        if (rightJoy != Vector2.zero)
        {
            trolley.Rotate(Vector3.forward * rightJoy.x * rotateSpeed * Time.deltaTime);

            Vector3 hookPos = hookBase.localPosition + Vector3.left * rightJoy.y * hookSpeed * Time.deltaTime;
            hookBase.localPosition = new Vector3(Mathf.Clamp(hookPos.x, -0.075f, 0.25f), hookPos.y, hookPos.z);
        }

        /*        Vector3 direction = attachPoint.position - hookPoint.position;
               float distance = direction.magnitude;

               rope.position = hookPoint.position + direction / 2; // middle point
               rope.LookAt(attachPoint.position);
               rope.localScale = new Vector3(0.1f, distance / 2, 0.1f); // adjust thickness and length */

        if (leftJoy != Vector2.zero)
        {
            stringLength -= leftJoy.y * ropeSpeed * Time.deltaTime;
            springJoint.maxDistance = stringLength;
        }
    }
}
