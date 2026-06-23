using UnityEngine;

public class ResetManager : MonoBehaviour
{
    private ResettablePhysicsObject[] resettableObjects;

    void Start()
    {
        Debug.Log("starting reset manager");
        resettableObjects = FindObjectsOfType<ResettablePhysicsObject>();
    }

    public void ResetAll()
    {
        Debug.Log("resetting all objects");
        foreach (var obj in resettableObjects)
        {
            obj.ResetPhysicsObject();
        }
    }
}