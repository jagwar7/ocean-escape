using UnityEngine;


public struct ObjectTracker
{
    public GameObject boatObject;
    public int objectId;

    public ObjectTracker(GameObject boatObject, int objectId)
    {
        this.boatObject = boatObject;
        this.objectId = objectId;  
    }
}


