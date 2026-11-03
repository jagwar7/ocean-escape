

using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WaveEntry
{
    [Tooltip("The enemy boat prefab to spawn (motorboat, jet ski, boss — any boat).")]
    public GameObject enemyPrefab;

    [Tooltip("How many of this boat in the wave.")]
    public int count = 1;
}

[System.Serializable]
public class WaveConfig
{
    [Tooltip("The boats in this wave: one row per boat type. A boss wave = one row, boss prefab, count 1.")]
    public List<WaveEntry> boats = new List<WaveEntry>();

    [Tooltip("Seconds to wait before this wave spawns, after the previous wave is cleared (for wave 1: after Play is pressed).")]
    public float delayBeforeWave = 2f;
}

public enum PropSide
{
    Both,
    Left,
    Right
}

[System.Serializable]
public class PropRule
{
    [Tooltip("The prop prefab to stream (island, rock, palm, broken ship...).")]
    public GameObject propPrefab;

    [Tooltip("Which side(s) of the route this prop appears on.")]
    public PropSide side = PropSide.Both;

    [Tooltip("Gap along the route between spawns of this prop, metres (random in range).")]
    public float minGap = 60f;
    public float maxGap = 110f;

    [Tooltip("Distance from the centre line, metres (random in range). Keep clear of the sailing lane.")]
    public float minOffset = 16f;
    public float maxOffset = 26f;
}

[CreateAssetMenu(fileName = "LevelConfig", menuName = "Ocean Escape/Level Config")]
public class LevelConfig : ScriptableObject
{
    [Header("Waves (in order)")]
    public List<WaveConfig> waves = new List<WaveConfig>();

    [Header("Props (streamed along the route, by rules)")]
    public List<PropRule> props = new List<PropRule>();

    [Header("Start")]
    [Tooltip("Place the hijacked cargo ship beside the boat at level start.")]
    public bool cargoShipAtStart = true;
}
