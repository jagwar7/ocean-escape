using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }

    [Header("Start content")]
    [Tooltip("The hijacked cargo ship prefab.")]
    [SerializeField] private GameObject cargoShipPrefab;
    [Tooltip("Where the cargo ship sits relative to the boat's start position (the boat always starts at 0,0,0). Behind-left: the camera looks backward, and the story is that you just escaped FROM this ship.")]
    [SerializeField] private Vector3 cargoShipOffset = new Vector3(-18f, 0f, -30f);

    [Header("Prop streaming")]
    [Tooltip("Keep the route filled this far AHEAD of the boat (metres). Props spawn beyond the camera and slide into view at the screen edges as the boat passes them.")]
    [SerializeField] private float fillAhead = 130f;
    [Tooltip("Also fill this far BEHIND the boat (metres), so the Home backdrop and the rear view are never empty. Props are destroyed once they fall this far behind.")]
    [SerializeField] private float fillBehind = 70f;
    [Tooltip("Gap along the route between prop spawns, metres (random in range). One range shared by every rule — the per-side placement ranges live in the PropConfig.")]
    [SerializeField] private float minGap = 45f;
    [SerializeField] private float maxGap = 90f;

    // TRACKER FOR SPAWNNED OBJECTS
    private readonly List<GameObject> _spawned = new List<GameObject>();

    private readonly List<GameObject> _props = new List<GameObject>();

    private class RuleState
    {
        public PropRule rule;
        public float nextZ;
    }


    private readonly List<RuleState> _ruleStates = new List<RuleState>();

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
    /// clears the previous level, resets the boat, places start content,
    /// and arms the prop streamer with the config's rules.
    /// </summary>
    public void Apply(LevelConfig config)
    {
        Clear();
        ResetPlayerBoat();
        if (config == null) return;

        if (config.cargoShipAtStart && cargoShipPrefab != null)
            Spawn(cargoShipPrefab, cargoShipOffset, Quaternion.identity);

        // Arm one cursor per valid rule, starting BEHIND the boat so the
        // rear view (Home backdrop) already has props in it.
        float boatZ = 0f;
        if (PlayerBoatMotor.Current != null)
            boatZ = PlayerBoatMotor.Current.transform.position.z;

        if (config.propConfig != null && config.propConfig.propRules != null)
        {
            for (int i = 0; i < config.propConfig.propRules.Count; i++)
            {
                PropRule rule = config.propConfig.propRules[i];
                if (rule == null || rule.propPrefab == null) continue;
                _ruleStates.Add(new RuleState
                {
                    rule = rule,
                    nextZ = boatZ - fillBehind + Random.Range(0f, 20f)
                });
            }
        }

        FillProps();   // fill the whole window immediately (Home backdrop)
    }

    private void Update()
    {
        if (_ruleStates.Count == 0) return;
        if (PlayerBoatMotor.Current == null) return;

        FillProps();
        DespawnProps();
    }

    // Place props until every rule's cursor is past the front of the window.
    private void FillProps()
    {
        float boatZ = PlayerBoatMotor.Current.transform.position.z;
        float fillUntil = boatZ + fillAhead;

        for (int i = 0; i < _ruleStates.Count; i++)
        {
            RuleState state = _ruleStates[i];
            PropRule rule = state.rule;

            while (state.nextZ < fillUntil)
            {
                bool goLeft;
                if (rule.propSide == PropPositionSide.Left) goLeft = true;
                else if (rule.propSide == PropPositionSide.Right) goLeft = false;
                else goLeft = Random.value < 0.5f;

                float x;
                if (goLeft) x = -Mathf.Abs(Random.Range(rule.minLeft, rule.maxLeft));
                else x = Mathf.Abs(Random.Range(rule.minRight, rule.maxRight));

                Vector3 pos = new Vector3(x, 0f, state.nextZ);
                Quaternion rot = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

                GameObject prop = Spawn(rule.propPrefab, pos, rot);
                if (prop != null) _props.Add(prop);



                float gap = Mathf.Max(5f, Random.Range(minGap, maxGap));
                state.nextZ += gap;
            }
        }
    }

    private void DespawnProps()
    {
        float despawnZ = PlayerBoatMotor.Current.transform.position.z - fillBehind;

        for (int i = _props.Count - 1; i >= 0; i--)
        {
            GameObject prop = _props[i];
            if (prop == null)
            {
                _props.RemoveAt(i);
                continue;
            }
            if (prop.transform.position.z < despawnZ)
            {
                _spawned.Remove(prop);
                _props.RemoveAt(i);
                Destroy(prop);
            }
        }
    }

    /// <summary>
    /// Instantiate a prefab under this manager and track it for Clear().
    /// All future spawning (enemies) goes through here too, so nothing
    /// spawned is ever forgotten.
    /// </summary>
    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null;
        GameObject obj = Instantiate(prefab, position, rotation, transform);
        _spawned.Add(obj);
        return obj;
    }

    /// <summary>Destroy everything this manager has spawned and disarm the streamer.</summary>
    public void Clear()
    {
        for (int i = 0; i < _spawned.Count; i++)
        {
            if (_spawned[i] != null)
                Destroy(_spawned[i]);
        }
        _spawned.Clear();
        _props.Clear();
        _ruleStates.Clear();
    }

    // The boat is a persistent scene object now, so nothing else resets
    // it between levels — this is where the reset lives.
    private void ResetPlayerBoat()
    {
        if (PlayerBoatMotor.Current != null)
            PlayerBoatMotor.Current.ResetToStart();
    }
}
