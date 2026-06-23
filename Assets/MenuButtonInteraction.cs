using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TestButton : MonoBehaviour
{
    public string buttonName;
    public CharacterTeleporter teleporter;
    public ResetManager resetManager;
    public void OnSelected(SelectEnterEventArgs args)
    {
        Debug.Log(">>> SELECT EVENT TRIGGERED <<< name: " + buttonName);
        if (buttonName == "switch_view")
        {
            teleporter.Teleport();
        }
        if (buttonName == "reset_objects")
        {
            resetManager.ResetAll();
        }
    }

}