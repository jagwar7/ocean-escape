

using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="Boat Config", menuName ="OceanEscape/BoatConfig")]
public class BoatConfig : ScriptableObject
{   

    [System.Serializable]
    public class Crew
    {
        [Tooltip("The pirate prefab that rides in this seat")]
        public GameObject piratePrefab;
        public PirateRole role = PirateRole.Gunner;
    }

    [Tooltip("Drag all the enemy crew prefab objects")]
    public List<Crew> crews = new List<Crew>();
}