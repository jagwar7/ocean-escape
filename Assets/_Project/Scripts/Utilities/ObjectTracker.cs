using UnityEngine;


public struct ObjectTracker
{
    public GameObject vehicleObject;
    public int objectId;

    public ObjectTracker(GameObject vehicleObject, int objectId)
    {
        this.vehicleObject = vehicleObject;
        this.objectId = objectId;  
    }
}


