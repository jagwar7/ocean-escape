using System.Collections.Generic;
using UnityEditor.Build.Content;
using UnityEngine;



[System.Serializable]
public class WaveEnemy
{
    public GameObject EnemyPrefab;
    public int prefabId;
    public int count;
    public float spawnDelay;
}



[CreateAssetMenu(fileName="WaveConfig", menuName ="Ocean Escape/Wave Config")]
public class WaveConfig : ScriptableObject
{
    public List<WaveEnemy> waveEnemies = new List<WaveEnemy>();
}
