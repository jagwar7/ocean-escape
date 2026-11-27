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
    [Tooltip("This list will keep track of current enemy boats")]
    public readonly List<ObjectTracker> spawnedEnemyBoatTracker = new List<ObjectTracker>();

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
    private int totalBoats;

    private void Awake()
    {
        slotTaken = new bool[slotPositions.Length];
        totalBoats = 0;
    }

    private void Update()
    {
        if (!activateSpawn) return;

        if (!hasInitialEnemySpawnned)
        {
            StartCoroutine(SpawnInitialEnemyBoat());
            hasInitialEnemySpawnned = true;
        }
        else if(initialSpawnDone)
        {
            SpawnRestEnemies();
        }
    }


    //——————————————————————————————————————————————————————————————————
    /// SUBSCRIBE ENEMY DEATH
    ///
    private void OnEnable()
    {
        EventBus.Subscribe<OnEnemyBoatDestroyed>(OnEnemyBoatDestroyed);
        EventBus.Subscribe<OnGameStateChanged>(OnGameStateChanged);
    }
    private void OnDisable()
    {
        EventBus.Unsubscribe<OnEnemyBoatDestroyed>(OnEnemyBoatDestroyed);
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

        if (spawnedEnemyBoatTracker.Count >= slotPositions.Length) return;                      // formation full
        if (currentSpawnedEnemyIndex >= currentLevelWaveConfig.waveEnemies.Count) return;   // LIMIT EXCEEDED

        WaveEnemyBoat currentEnemyBoat = currentLevelWaveConfig.waveEnemies[currentSpawnedEnemyIndex];
        if (!IsSpawnable(currentEnemyBoat))
        {
            currentSpawnedEnemyIndex++;
            return;
        }

        if (SpawnBoat(currentEnemyBoat))
        {
            currentSpawnedEnemyIndex++;   
        }
    }
    //————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————————








    //——————————————————————————————————————————————————————————————————
    /// <summary>
    /// THIS FUNCTION WILL SPAWN 3 ENEMEIES INITAILLY ON GAMEPALY SATRTS
    /// LATER REST ENEMY BOATS WILL BE SPAWNNED IF ONE REMOVED FROM SLOT
    /// </summary>
    private IEnumerator SpawnInitialEnemyBoat()
    {
        WaveConfig waveConfig = GetWaveConfig();
        if (waveConfig == null) yield break;
        totalBoats = waveConfig.waveEnemies.Count; // ASSIGN TOTAL BOATS AT FIRST

        Debug.Log($"<color=red> TOTAL BOATS ON THIS LEVE: {totalBoats}</color>");

        while (spawnedEnemyBoatTracker.Count < slotPositions.Length
               && currentSpawnedEnemyIndex < waveConfig.waveEnemies.Count)
        {
            WaveEnemyBoat currentEnemy = waveConfig.waveEnemies[currentSpawnedEnemyIndex];
            if (!IsSpawnable(currentEnemy))
            {
                currentSpawnedEnemyIndex++;
                continue;
            }

            if (!SpawnBoat(currentEnemy))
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
    ///  THIS FUNCITON WILL SPAWN ENEMY BAOT AND ASSIGN
    /// </summary>
    private bool SpawnBoat(WaveEnemyBoat waveEnemy)
    {
        if (PlayerBoatMotor.Current == null) return false;

        int slotIndex = GetFreeSlotIndex();
        if (slotIndex < 0) return false;   // NO FREE SLOT --> FALL BACK

        SlotPosition slot = slotPositions[slotIndex];
        Transform player = PlayerBoatMotor.Current.transform;

        GameObject spawnnedBoat = Instantiate(waveEnemy.EnemyPrefab);

        // ASSIGN SLOT POSITION
        spawnnedBoat.transform.position = new Vector3(
            player.position.x + slot.laneOffset * 3f,   // X
            0f,                                         // Y
            player.position.z - spawnBehindOffset);     // Z
        spawnnedBoat.transform.rotation = Quaternion.identity;

        EnemyBoat enemyBoat = spawnnedBoat.GetComponent<EnemyBoat>();
        if (enemyBoat == null)
        {
            Debug.LogWarning(name + ": enemy prefab '" + waveEnemy.EnemyPrefab.name + "' has no EnemyBoat script.", this);
            Destroy(spawnnedBoat);
            return false;
        }

        enemyBoat.laneOffset = slot.laneOffset;
        enemyBoat.slotDistance = slot.distanceOffset;

        AddEnemyBoatToTracker(spawnnedBoat, nextEnemyId++, slotIndex);
        return true;
    }
    //——————————————————————————————————————————————————————————————————







    //——————————————————————————————————————————————————————————————————
    /// <summary>
    ///  ----- ADD AND REMOVE ENEMY BOAT TO TRACKER + SLOT ASSIGN -----
    /// </summary>
    private void AddEnemyBoatToTracker(GameObject spawnnedBoatRef, int id, int slotIndex)
    {
        spawnedEnemyBoatTracker.Add(new ObjectTracker(spawnnedBoatRef, id));
        slotTaken[slotIndex] = true;
        slotByEnemyId[id] = slotIndex;
        spawnnedBoatRef.GetComponent<EnemyBoat>().Init(id);
    }

    // REMOVE ENEMY BOAT FROM TRACKER AND CHECK IF , NO ENEMY BOAT IS IN 
    // TRACKER LIST, IF NOTHING PRESENT MEANS, GAME WON
    private void RemoveEnemyBoatFromTracker(int id)
    {
        for (int i = 0; i < spawnedEnemyBoatTracker.Count; i++)
        {
            if (spawnedEnemyBoatTracker[i].objectId == id)
            {
                spawnedEnemyBoatTracker.RemoveAt(i);

                if (slotByEnemyId.TryGetValue(id, out int slotIndex))
                {
                    slotTaken[slotIndex] = false;   // RESET SLOT
                    slotByEnemyId.Remove(id);       
                    totalBoats--;                   // REDUCE BOAT COUNT
                    Debug.Log($"<color=red> REMOVED BOAT , LEFT = {totalBoats}</color>");
                }
                if(spawnedEnemyBoatTracker.Count == 0 && totalBoats == 0)
                {
                    Debug.Log($"<color=orange> TRY WIN   </color>");
                    OnAllBoatClear();
                }
            }
        }
    }
    //——————————————————————————————————————————————————————————————————







    //——————————————————————————————————————————————————————————————————
    void OnEnemyBoatDestroyed(OnEnemyBoatDestroyed e)
    {
        RemoveEnemyBoatFromTracker(e.Id);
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

    private bool IsSpawnable(WaveEnemyBoat waveEnemy)
    {
        return waveEnemy != null
               && waveEnemy.EnemyPrefab != null
               && waveEnemy.EnemyPrefab.GetComponent<EnemyBoat>() != null;
    }
    //——————————————————————————————————————————————————————————————————






    //——————————————————————————————————————————————————————————————————
    private void CleanupEnemies()
    {
        activateSpawn = false;
        for (int i = 0; i < spawnedEnemyBoatTracker.Count; i++)
        {
            if (spawnedEnemyBoatTracker[i].boatObject != null)
            {
                Destroy(spawnedEnemyBoatTracker[i].boatObject);
            }
        }
        spawnedEnemyBoatTracker.Clear();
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
    void OnAllBoatClear()
    {
        // ACTIVATE WIN STATE
        if(LevelManager.Instance != null) LevelManager.Instance.CompleteCurrentLevel();
    }


    private WaveConfig GetWaveConfig()
    {
        if (LevelManager.Instance == null || LevelManager.Instance.CurrentLevelConfig == null) return null;
        return LevelManager.Instance.CurrentLevelConfig.waveConfig;
    }

}
