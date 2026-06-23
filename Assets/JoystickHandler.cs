using UnityEngine;
using UnityEngine.InputSystem;

public class JoystickAndButtonHandler : MonoBehaviour
{
/*     [Header("🕹️ Joysticks")]
    public InputActionProperty leftJoystickAction;   // Primary2DAxis (vasen ohjain)
    public InputActionProperty rightJoystickAction;  // Primary2DAxis (oikea ohjain)

    [Header("🔘 Buttons - Left Hand")]
    public InputActionProperty leftTriggerAction;    // Trigger (float)
    public InputActionProperty leftGripAction;       // Grip (float) */
    public InputActionProperty leftPrimaryButton;    // A / X -painike (bool)
    // public InputActionProperty leftSecondaryButton;    // B / Y -painike (bool)

    // [Header("🔘 Buttons - Right Hand")]
    //public InputActionProperty rightTriggerAction;
    //public InputActionProperty rightGripAction;
    
    //public InputActionProperty rightSecondaryButton;    // B / Y -painike (bool) 

    public GameObject menuObject;
    private bool isMenuVisible = false;

    void Update()
    {
        /*         // 🕹️ Joystickit
                Vector2 leftJoy = leftJoystickAction.action.ReadValue<Vector2>();
                Vector2 rightJoy = rightJoystickAction.action.ReadValue<Vector2>();

                if (leftJoy != Vector2.zero)
                {
                    Debug.Log("Left Joystick: " + leftJoy);
                }

                if (rightJoy != Vector2.zero)
                {
                    Debug.Log("Right Joystick: " + rightJoy);
                }

                // 🔘 Painikkeet (voit käyttää kynnysarvoja float-napeille)
                if (leftTriggerAction.action.ReadValue<float>() > 0.5f)
                {
                    //Debug.Log("Left Trigger pressed");
                }

                if (leftGripAction.action.ReadValue<float>() > 0.5f)
                {
                    //Debug.Log("Left Grip pressed");
                } */

        if (leftPrimaryButton.action.WasPressedThisFrame())
        {
            isMenuVisible = !isMenuVisible;
            menuObject.SetActive(isMenuVisible);

        }

        /*         if (leftSecondaryButton.action.WasPressedThisFrame())
                {
                    Debug.Log("Left Secondary Button pressed");
                }

                if (rightTriggerAction.action.ReadValue<float>() > 0.5f)
                {
                    //Debug.Log("Right Trigger pressed");
                }

                if (rightGripAction.action.ReadValue<float>() > 0.5f)
                {
                    //Debug.Log("Right Grip pressed");
                }
        */

        /*

        if (rightSecondaryButton.action.WasPressedThisFrame())
        {
            Debug.Log("Right Secondary Button pressed");
        }*/
    } 
}
