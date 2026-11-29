using System.Collections.Generic;
using System.Collections;
using UnityEngine;

[System.Serializable]
public struct SlotPosition
{
    public float laneOffset;
    public float distanceOffset;

    public SlotPosition(float laneOffset, float distanceOffset)
    {
        this.laneOffset = laneOffset;
        this.distanceOffset = distanceOffset;
    }
}

public class WaveManager : MonoBehaviour
{
    [Tooltip("This list will keep track of current enemy vehicles")]
    public readonly List<ObjectTracker> spawnedEnemyVehicleTracker = new List<ObjectTracker>();

    public float spawnBehindOffset = 5f;

    [Tooltip("The formation: one slot per active enemy. Slot 0 = left/back, slot 1 = centre/close, slot 2 = right/back.")]
    public SlotPosition[] slotPositions = new SlotPosition[]
    {
        new SlotPosition(-7f, 20f),
        new SlotPosition(0f, 15f),
        new SlotPosition(7f, 20f)
    };

    private int currentSpawnedEnemyIndex = 0;
    private bool activateSpawn = false;
    private bool hasInitialEnemySpawnned = false;
    private bool initialSpawnDone = false;

    private bool[] slotTaken;
    private readonly Dictionary<int, int> slotByEnemyId = new Dictionary<int, int>();

    private int nextEnemyId = 1;
    private int totalEnemies;

    private void Awake()
    {
        slotTaken = new bool[slotPositions.Length];
        totalEnemies = 0;
    }

    private void Update()
    {
        if (!activateSpawn) return;

        if (!hasInitialEnemySpawnned)
        {
            StartCoroutine(SpawnInitialEnemies());
            hasInitialEnemySpawnned = true;
        }
        else if (initialSpawnDone)
        {
            SpawnRestEnemies();
        }
    }






    //——————————————————————————————————————————————————————————————————
    /// SUBSCRIBE ENEMY DEATH
    ///
    private void OnEnable()
    {
        EventBus.Subscribe<OnEnemyVehicleDestroyed>(OnEnemyVehicleDestroyed);
        EventBus.Subscribe<OnGameStateChanged>(OnGameStateChanged);
    }
    private void OnDisable()
    {
        EventBus.Unsubscribe<OnEnemyVehicleDestroyed>(OnEnemyVehicleDestroyed);
        EventBus.Unsubscribe<OnGameStateChanged>(OnGameStateChanged);
    }
    //——————————————————————————————————————————————————————————————————






    //————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————
    private void OnGameStateChanged(OnGameStateChanged e)
    {
        if (e.CurrentState == GameState.Playing)
        {
            activateSpawn = true;
        }
        else if (
            e.CurrentState == GameState.MainMenu ||
            e.CurrentState == GameState.LevelComplete ||
            e.CurrentState == GameState.LevelPreComplete ||
            e.CurrentState == GameState.LevelFail
        )
        {
            CleanupEnemies();
        }
    }
    //————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————







    //————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————
    /// <summary>
    ///
    ///
    /// </summary>
    public void SpawnRestEnemies()
    {
        WaveConfig currentLevelWaveConfig = GetWaveConfig();
        if (currentLevelWaveConfig == null) return;

        if (spawnedEnemyVehicleTracker.Count >= slotPositions.Length) return;                      // formation full
        if (currentSpawnedEnemyIndex >= currentLevelWaveConfig.waveEnemies.Count) return;   // LIMIT EXCEEDED

        WaveEnemyVehicle currentEnemy = currentLevelWaveConfig.waveEnemies[currentSpawnedEnemyIndex];
        if (!IsSpawnable(currentEnemy))
        {
            currentSpawnedEnemyIndex++;
            return;
        }

        if (SpawnEnemy(currentEnemy))
        {
            currentSpawnedEnemyIndex++;
        }
    }
    //————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————







    //——————————————————————————————————————————————————————————————————
    /// <summary>
    /// THIS FUNCTION WILL SPAWN 3 ENEMIES INITIALLY ON GAMEPLAY STARTS
    /// LATER REST ENEMY VEHICLES WILL BE SPAWNED IF ONE REMOVED FROM SLOT
    /// </summary>
    private IEnumerator SpawnInitialEnemies()
    {
        WaveConfig waveConfig = GetWaveConfig();
        if (waveConfig == null) yield break;
        totalEnemies = waveConfig.waveEnemies.Count; // ASSIGN TOTAL ENEMIES AT FIRST

        Debug.Log($"<color=red> TOTAL ENEMIES ON THIS LEVEL: {totalEnemies}</color>");

        while (spawnedEnemyVehicleTracker.Count < slotPositions.Length
               && currentSpawnedEnemyIndex < waveConfig.waveEnemies.Count)
        {
            WaveEnemyVehicle currentEnemy = waveConfig.waveEnemies[currentSpawnedEnemyIndex];
            if (!IsSpawnable(currentEnemy))
            {
                currentSpawnedEnemyIndex++;
                continue;
            }

            if (!SpawnEnemy(currentEnemy))
            {
                yield break;
            }
            currentSpawnedEnemyIndex++;
            yield return new WaitForSeconds(Random.Range(3f, 6f));
        }
        hasInitialEnemySpawnned = true;
        initialSpawnDone = true;
    }
    //——————————————————————————————————————————————————————————————————







    //——————————————————————————————————————————————————————————————————
    /// <summary>
    ///  THIS FUNCTION WILL SPAWN ENEMY VEHICLE AND ASSIGN
    /// </summary>
    private bool SpawnEnemy(WaveEnemyVehicle waveEnemy)
    {
        if (PlayerBoatMotor.Current == null) return false;

        int slotIndex = GetFreeSlotIndex();
        if (slotIndex < 0) return false;   // NO FREE SLOT --> FALL BACK

        SlotPosition slot = slotPositions[slotIndex];
        Transform player = PlayerBoatMotor.Current.transform;

        GameObject spawnedEnemy = Instantiate(waveEnemy.EnemyPrefab);

        // ASSIGN SLOT POSITION
        spawnedEnemy.transform.position = new Vector3(
            player.position.x + slot.laneOffset * 3f,   // X
            0f,                                         // Y
            player.position.z - spawnBehindOffset);     // Z
        spawnedEnemy.transform.rotation = Quaternion.identity;

        EnemyVehicle enemyVehicle = spawnedEnemy.GetComponent<EnemyVehicle>();
        if (enemyVehicle == null)
        {
            Debug.LogWarning(name + ": enemy prefab '" + waveEnemy.EnemyPrefab.name + "' has no EnemyVehicle script.", this);
            Destroy(spawnedEnemy);
            return false;
        }

        enemyVehicle.AssignSlot(slot.laneOffset, slot.distanceOffset);

        AddEnemyVehicleToTracker(spawnedEnemy, nextEnemyId++, slotIndex);
        return true;
    }
    //——————————————————————————————————————————————————————————————————







    //——————————————————————————————————————————————————————————————————
    /// <summary>
    ///  ----- ADD AND REMOVE ENEMY VEHICLE TO TRACKER + SLOT ASSIGN ——
    /// </summary>
    private void AddEnemyVehicleToTracker(GameObject spawnedEnemyRef, int id, int slotIndex)
    {
        spawnedEnemyVehicleTracker.Add(new ObjectTracker(spawnedEnemyRef, id));
        slotTaken[slotIndex] = true;
        slotByEnemyId[id] = slotIndex;
        spawnedEnemyRef.GetComponent<EnemyVehicle>().Init(id);
    }

    // REMOVE ENEMY VEHICLE FROM TRACKER AND CHECK IF, NO ENEMY VEHICLE IS IN
    // TRACKER LIST, IF NOTHING PRESENT MEANS, GAME WON
    private void RemoveEnemyVehicleFromTracker(int id)
    {
        for (int i = 0; i < spawnedEnemyVehicleTracker.Count; i++)
        {
            if (spawnedEnemyVehicleTracker[i].objectId == id)
            {
                spawnedEnemyVehicleTracker.RemoveAt(i);

                if (slotByEnemyId.TryGetValue(id, out int slotIndex))
                {
                    slotTaken[slotIndex] = false;   // RESET SLOT
                    slotByEnemyId.Remove(id);
                    totalEnemies--;                   // REDUCE ENEMY COUNT
                    Debug.Log($"<color=red> REMOVED ENEMY, LEFT = {totalEnemies}</color>");
                }
                if (spawnedEnemyVehicleTracker.Count == 0 && totalEnemies == 0)
                {
                    Debug.Log($"<color=orange> TRY WIN   </color>");
                    OnAllEnemiesClear();
                }
            }
        }
    }
    //——————————————————————————————————————————————————————————————————







    //——————————————————————————————————————————————————————————————————
    void OnEnemyVehicleDestroyed(OnEnemyVehicleDestroyed e)
    {
        RemoveEnemyVehicleFromTracker(e.Id);
    }

    private int GetFreeSlotIndex()
    {
        if (slotTaken == null) return -1;
        for (int i = 0; i < slotTaken.Length; i++)
        {
            if (!slotTaken[i]) return i;
        }
        return -1;
    }

    private bool IsSpawnable(WaveEnemyVehicle waveEnemy)
    {
        return waveEnemy != null
               && waveEnemy.EnemyPrefab != null
               && waveEnemy.EnemyPrefab.GetComponent<EnemyVehicle>() != null;
    }
    //——————————————————————————————————————————————————————————————————







    //——————————————————————————————————————————————————————————————————
    private void CleanupEnemies()
    {
        activateSpawn = false;
        for (int i = 0; i < spawnedEnemyVehicleTracker.Count; i++)
        {
            if (spawnedEnemyVehicleTracker[i].vehicleObject != null)
            {
                Destroy(spawnedEnemyVehicleTracker[i].vehicleObject);
            }
        }
        spawnedEnemyVehicleTracker.Clear();
        currentSpawnedEnemyIndex = 0;
        hasInitialEnemySpawnned = false;
        initialSpawnDone = false;

        slotByEnemyId.Clear();
        if (slotTaken != null)
        {
            for (int i = 0; i < slotTaken.Length; i++)
            {
                slotTaken[i] = false;
            }
        }
    }
    //——————————————————————————————————————————————————————————————————






    //——————————————————————————————————————————————————————————————————
    void OnAllEnemiesClear()
    {
        // ACTIVATE WIN STATE
        if (LevelManager.Instance != null) LevelManager.Instance.CompleteCurrentLevel();
    }

    private WaveConfig GetWaveConfig()
    {
        if (LevelManager.Instance == null || LevelManager.Instance.CurrentLevelConfig == null) return null;
        return LevelManager.Instance.CurrentLevelConfig.waveConfig;
    }
}
