using System.Collections.Generic;
using UnityEngine;



[System.Serializable]
public class WaveEnemyBoat
{
    public GameObject EnemyPrefab;
    public int prefabId;
    public int count; // NUMBER OF COPY OF THIS ENEMY TO SPAWN IN THIS WAVE
    public float spawnDelay;
}



[CreateAssetMenu(fileName="WaveConfig", menuName ="Ocean Escape/Wave Config")]
public class WaveConfig : ScriptableObject
{
    public List<WaveEnemyBoat> waveEnemies = new List<WaveEnemyBoat>();
}
