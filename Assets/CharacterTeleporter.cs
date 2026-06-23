using UnityEngine;

public class CharacterTeleporter : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public Transform xrOriginTransform;

    private bool atPointA = false;

    // This method can now be called from another script
    public void Teleport()
    {
        
        if (xrOriginTransform == null)
        {
            Debug.LogWarning("XR Origin not set!");
            return;
        }
        // Move the XR Origin to the selected point
        xrOriginTransform.position = atPointA ? pointB.position : pointA.position;
        atPointA = !atPointA;
    }
}
