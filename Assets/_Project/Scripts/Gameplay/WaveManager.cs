using System.Collections.Generic;
using UnityEngine;


public class WaveManager : MonoBehaviour
{
    [Tooltip("This list will keep track of current enemy boats")]
    public readonly List<ObjectTracker> spawnedEnemyTracker = new List<ObjectTracker>();

    public float spawnBehindOffset = 75f;
    public float sidePosistionOffset = 30f; // SPAWN LEFT OR RIGHT SIDE
    private int currentSpawnedEnemyIndex = 0;
    private bool activateSpawn = false;
    private bool hasInitialEnemySpawnned = false;

    private void Update()
    {
        if (activateSpawn && spawnedEnemyTracker.Count == 0)
        {
            // SPAWN WAVES
            WaveConfig waveConfig = GetWaveConfig();
            if(waveConfig == null || currentSpawnedEnemyIndex >= waveConfig.waveEnemies.Count) return;
            
            Debug.Log(SpawnInitialEnemies());
            if (!SpawnInitialEnemies())
            {
                Debug.Log("Initial Enemy Spawn Failed");
            }
            else
            {   
                SpawnRestEnemies();
                Debug.Log("Rest Enemy Spawned");
            }
        }
    }


    //------------------------------------------------------------------------------------------------------------------------------------
    /// SUBSCRIBE ENEMY DEATH
    /// 
    private void OnEnable()
    {
        EventBus.Subscribe<EnemyDied>(OnEnemyDied);
        EventBus.Subscribe<GameStateChanged>(OnGameStateChanged);
    }
    private void OnDisable()
    {
        EventBus.Unsubscribe<EnemyDied>(OnEnemyDied);
        EventBus.Unsubscribe<GameStateChanged>(OnGameStateChanged);
    }
    //------------------------------------------------------------------------------------------------------------------------------------






    //------------------------------------------------------------------------------------------------------------------------------------
    /// <summary>
    /// 
    /// </summary>
    private void OnGameStateChanged(GameStateChanged e)
    {
        if(e.CurrentState == GameState.Playing)
        {
            activateSpawn = true;
        }else if(
            e.CurrentState == GameState.MainMenu ||
            e.CurrentState == GameState.LevelComplete ||
            e.CurrentState == GameState.LevelPreComplete ||
            e.CurrentState == GameState.LevelFail
        )
        {
            CleanupEnemies();
        }
    }
    
    //------------------------------------------------------------------------------------------------------------------------------------







    //------------------------------------------------------------------------------------------------------------------------------------
    /// <summary>
    /// This function will spawn a new enemy if enemy tracker has less than three enemies. 
    /// It's mean if current level has less than three enemy it will spawn another enemy from enemy config list
    /// </summary>
    public void SpawnRestEnemies()
    {
        WaveConfig currentLevelWaveConfig = GetWaveConfig();
        if(currentLevelWaveConfig == null) return;

        // IF NO THERE IS NO ENEMY IN CURRENT WAVE --> SPAWN NEW WAVE
        if(spawnedEnemyTracker.Count < 3) 
        {
            List<WaveEnemy> waveEnemies = currentLevelWaveConfig.waveEnemies;
            if(waveEnemies.Count<=0) return;                                   // IF NO ENEMIES

            if(currentSpawnedEnemyIndex >= waveEnemies.Count) return;          // IF WAVE INDEX EXCEED

            WaveEnemy currentEnemy = waveEnemies[currentSpawnedEnemyIndex];
            if(currentEnemy == null) return;

            SpawnBoat(currentEnemy);
            
            currentSpawnedEnemyIndex++; // INCREASE SPAWNEED ENEMY INDEX TO TRACK THE LAST SPAWNNED ENEMY
        }
    }
    //------------------------------------------------------------------------------------------------------------------------------------








    //------------------------------------------------------------------------------------------------------------------------------------
    /// <summary>
    /// This function will spawn three enemies for initial enemy setup just after the gameplay starts.
    /// Current enemy pointer index will be upgraded for future tracking
    /// </summary>
    private bool SpawnInitialEnemies()
    {
        WaveConfig waveConfig = GetWaveConfig();
        if(waveConfig == null) return false;

        // SPAWN INITAL 3 ENEMY
        if(waveConfig.waveEnemies.Count >= 3)
        {
            for(int i = 0; i<waveConfig.waveEnemies.Count; i++)
            {
                if (!SpawnBoat(waveConfig.waveEnemies[currentSpawnedEnemyIndex]))
                {
                    return false;
                }else
                {
                    currentSpawnedEnemyIndex++;
                }
            }
        }
        else
        {
            return false;
        }
        return true;
    }
    //------------------------------------------------------------------------------------------------------------------------------------







    //------------------------------------------------------------------------------------------------------------------------------------
    /// <summary>
    //  This function will spawn any moving boat behind the player boat, as well as add the boat object to the object tracker 
    //  so that in future, If any boat gets destroyed, then it can be easily removed from the tracker list.
    /// </summary>
    /// <param name="boatPrefab"></param>
    /// <param name="trackerId"></param>
    private bool SpawnBoat(WaveEnemy waveEnemy)
    {   
        if(PlayerBoatMotor.Current == null) return false;

        //PLAYER BOAT'S Z AND X POSITOINS
        float playerBoatPosZ = PlayerBoatMotor.Current.transform.position.z - spawnBehindOffset;
        int randomX = Random.Range(1,3);
        float boatRandomPosX = PlayerBoatMotor.Current.transform.position.x - (randomX == 1? sidePosistionOffset : -sidePosistionOffset);
        GameObject spawnnedBoat = Instantiate(waveEnemy.EnemyPrefab);
        spawnnedBoat.transform.position = new Vector3(boatRandomPosX, 0, playerBoatPosZ);
        AddEnemyToTracker(spawnnedBoat, waveEnemy.prefabId);   //ADD TO TRACKER
        return true;
    }
    //------------------------------------------------------------------------------------------------------------------------------------







    //------------------------------------------------------------------------------------------------------------------------------------
    /// <summary>
    ///  ----- ADD AND REMOVE ENEMY TO TRACKER ----
    /// </summary>
    /// <param name="id"></param>
    // REMOVE ENEMY FROM TRACKER ON DEATH OF ENEMY
    private bool RemoveEnemyFromTracker(int id)
    {
       for(int i = 0; i<spawnedEnemyTracker.Count; i++)
        {
            if(spawnedEnemyTracker[i].objectId == id)
            {
                spawnedEnemyTracker.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    void OnEnemyDied(EnemyDied e)
    {
        RemoveEnemyFromTracker(e.Id);
    }

    private void AddEnemyToTracker(GameObject spawnnedBoatRef, int id)
    {
        spawnedEnemyTracker.Add(new ObjectTracker(spawnnedBoatRef, id));
        spawnnedBoatRef.GetComponent<EnemyBoat>().Init(id);
    }
    //------------------------------------------------------------------------------------------------------------------------------------






    //------------------------------------------------------------------------------------------------------------------------------------
    private void CleanupEnemies()
    {
        activateSpawn = false;
        for(int i = 0; i<spawnedEnemyTracker.Count; i++)
        {
            if(spawnedEnemyTracker[i].gameObject != null)
            {
                Destroy(spawnedEnemyTracker[i].gameObject);
            }
        }
        spawnedEnemyTracker.Clear();
        currentSpawnedEnemyIndex = 0;
    }

    private WaveConfig GetWaveConfig()
    {
        if(LevelManager.Instance == null || LevelManager.Instance.CurrentConfig == null) return null;
        return LevelManager.Instance.CurrentConfig.waveConfig;
    }

}