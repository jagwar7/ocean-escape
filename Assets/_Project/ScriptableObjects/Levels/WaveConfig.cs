using System.Collections.Generic;
using UnityEditor.Build.Content;
using UnityEngine;



[System.Serializable]
public class WaveEntry
{
    public GameObject EnemyPrefab;
    public int prefabId;
    public int count;
}

[System.Serializable]
public class Wave
{
    public List<WaveEntry> enemyBoats = new List<WaveEntry>();
    public float delayBeforeWave = 2f;
}


[CreateAssetMenu(fileName="WaveConfig", menuName ="Ocean Escape/Wave Config")]
public class WaveConfig : ScriptableObject
{
    public List<Wave> waves = new List<Wave>();
}
