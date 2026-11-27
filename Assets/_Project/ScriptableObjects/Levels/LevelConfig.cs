using UnityEngine;



[CreateAssetMenu(fileName = "LevelConfig", menuName = "Ocean Escape/Level Config")]
public class LevelConfig : ScriptableObject
{
    [Header("Content (assign the separate config assets)")]
    [Tooltip("Which prop set dresses this level's sea.")]
    public PropConfig propConfig;

    [Tooltip("Which wave set attacks in this level.")]
    public WaveConfig waveConfig;

    [Header("Start")]
    [Tooltip("Place the hijacked cargo ship beside the boat at level start.")]
    public bool cargoShipAtStart = true;

    [Header("Level Rewards")]
    public int cashAmount;
    public int diamondAmount;
}
