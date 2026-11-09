using UnityEngine;


public struct ObjectTracker
{
    public GameObject gameObject;
    public int objectId;

    public ObjectTracker(GameObject gameObject, int objectId)
    {
        this.gameObject = gameObject;
        this.objectId = objectId;  
    }
}


