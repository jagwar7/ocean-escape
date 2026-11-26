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
    [SerializeField] private float fillBehind = 150f;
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



    private void Update()
    {
        if (_ruleStates.Count == 0) return;
        if (PlayerBoatMotor.Current == null) return;

        FillProps();
        DespawnProps();
    }





    // —————————————————————————————————————————————————————————————————————————————————————————————————
    /// <summary>
    /// APPLY LEVEL CONFIGURATION TO SPAWN MANAGER, SPAWNING CARGO SHIP AND PROPS BASED ON CONFIGURATION
    /// </summary>
    /// <param name="config"></param>
    public void Apply(LevelConfig config)
    {
        // CLEARED EXISTING SPAWN ITEMS FIRST 
        ClearSpawnnedItems();
        if (config == null) return;

        if (config.cargoShipAtStart && cargoShipPrefab != null)
            Spawn(cargoShipPrefab, cargoShipOffset, Quaternion.identity);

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
                    nextZ = boatZ - fillBehind + Random.Range(40f, 60f)
                });
            }
        }

        FillProps();   // fill the whole window immediately (Home backdrop)
    }
    // —————————————————————————————————————————————————————————————————————————————————————————————————





    

    // —————————————————————————————————————————————————————————————————————————————————————————————————
    // ------- SPAWN AND TRACK OBJECTS (ENEMIES, PROPS, ETC) -------
    /// <summary>
    /// THIS FUNCTION WILL SPAWN PROPS BASED ON THE GIVEN RULES AND CONFIGURATION IN REALITIME
    /// </summary>
    private void FillProps()
    {
        if(PlayerBoatMotor.Current == null) return;
        float boatZ = PlayerBoatMotor.Current.transform.position.z;
        float fillUntil = boatZ + fillAhead;

        for (int i = 0; i < _ruleStates.Count; i++)
        {
            RuleState state = _ruleStates[i];
            PropRule rule = state.rule;

            while (state.nextZ < fillUntil)
            {
                // DECIDE  WHETHER GO LEFT OR RIGHT BASED ON PROPS ITEM
                bool goLeft;
                if (rule.propSide == PropPositionSide.Left) goLeft = true;
                else if (rule.propSide == PropPositionSide.Right) goLeft = false;
                else goLeft = Random.value < 0.5f;

                // IF LEFT ---> SPANW LEFT WITHIN RANGE
                float x;
                if (goLeft) x = Mathf.Abs(Random.Range(rule.minLeft, rule.maxLeft));
                // ELSE SPAWN RIGHT WITHIN RANGE
                else {
                    Debug.Log($"<color=green> Left : {rule.maxRight} , Right: {rule.minRight}</color>");
                    x = -Mathf.Abs(Random.Range(rule.minRight, rule.maxRight));
                    Debug.Log($"<color=red> RIGHT X: {x}</color>");    
                }

                // SPAWN POSITION
                Vector3 pos = new Vector3(x, 0f, state.nextZ);

                // RANDOM ROTAION OF EACH PROP ITEMS
                Quaternion rot = Quaternion.Euler(0f, Random.Range(0f, 45f), 0f);

                GameObject prop = Spawn(rule.propPrefab, pos, rot);
                if (prop != null) _props.Add(prop);

                Debug.Log($"<color=red>PROP OBJECT: {prop.name} --- {pos}</color>");


                float gap = Mathf.Max(25f, Random.Range(minGap, maxGap));
                state.nextZ += gap;
            }
        }
    }
    // —————————————————————————————————————————————————————————————————————————————————————————————————







    // —————————————————————————————————————————————————————————————————————————————————————————————————
    /// <summary>
    /// THIS FUNCTION WILL MOVE THE SPAWNNED PROPS ON FORWARD
    /// </summary>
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
    // —————————————————————————————————————————————————————————————————————————————————————————————————








    // ————————————————————————————————————————————————————————————————————————
    // SPAWN PROPS GAME OBJECTS AND ADD TO TRACKER LIST
    private GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null;
        GameObject obj = Instantiate(prefab, position, rotation, transform);
        _spawned.Add(obj);
        return obj;
    }
    // ————————————————————————————————————————————————————————————————————————






    
    // ————————————————————————————————————————————————————————————————————————
    /// <summary>
    /// THIS FUNCTION WILL DESTROY ALL SPAWNED OBJECTS AND CLEAR THE TRACKER LISTS
    /// </summary>
    private void ClearSpawnnedItems()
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
    // ————————————————————————————————————————————————————————————————————————

}
