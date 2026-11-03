using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }

    [Header("Start content")]
    [Tooltip("The hijacked cargo ship prefab. Leave empty until the prop exists (Day 3) — Apply() then simply skips it.")]
    [SerializeField] private GameObject cargoShipPrefab;
    [Tooltip("Where the cargo ship sits relative to the boat's start position (the boat always starts at 0,0,0).")]
    [SerializeField] private Vector3 cargoShipOffset = new Vector3(-16f, 0f, 8f);

    // Everything this manager has spawned for the current level.
    // RAM only; rebuilt on every Apply.
    private readonly List<GameObject> _spawned = new List<GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Build a level from its config. Always starts from a clean scene:
    /// clears the previous level, resets the boat, places start content.
    /// </summary>
    public void Apply(LevelConfig config)
    {
        Clear();
        ResetPlayerBoat();
        if (config == null) return;

        if (config.cargoShipAtStart && cargoShipPrefab != null)
            Spawn(cargoShipPrefab, cargoShipOffset, Quaternion.identity);
    }

    /// <summary>
    /// Instantiate a prefab under this manager and track it for Clear().
    /// All future spawning (props, enemies) goes through here so nothing
    /// spawned is ever forgotten.
    /// </summary>
    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null;
        GameObject obj = Instantiate(prefab, position, rotation, transform);
        _spawned.Add(obj);
        return obj;
    }

    /// <summary>Destroy everything this manager has spawned.</summary>
    public void Clear()
    {
        for (int i = 0; i < _spawned.Count; i++)
        {
            if (_spawned[i] != null)
                Destroy(_spawned[i]);
        }
        _spawned.Clear();
    }

    // The boat is a persistent scene object now, so nothing else resets
    // it between levels — this is where the reset lives.
    private void ResetPlayerBoat()
    {
        if (PlayerBoatMotor.Current != null)
            PlayerBoatMotor.Current.ResetToStart();
    }
}
