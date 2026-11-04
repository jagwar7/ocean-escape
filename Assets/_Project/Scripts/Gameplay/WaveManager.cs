using System.Collections.Generic;
using UnityEngine;


public class WaveManager : MonoBehaviour
{
    [Tooltip("This list will keep track of current enemy boats")]
    public readonly List<ObjectTracker> currentWaveTracker = new List<ObjectTracker>();

    public float spawnBehindOffset = 75f;
    public float sidePosistionOffset = 30f; // SPAWN LEFT OR RIGHT SIDE
    private int currentWaveIndex = 0;
    private bool activateSpawn = false;
    private float waveTimer = 0f;


    private void Update()
    {
        if (activateSpawn && currentWaveTracker.Count == 0)
        {
            // SPAWN WAVES
            WaveConfig waveConfig = GetWaveConfig();
            if(waveConfig == null || currentWaveIndex >= waveConfig.waves.Count) return;
            waveTimer += Time.deltaTime;
            if(waveTimer  >= waveConfig.waves[currentWaveIndex].delayBeforeWave)
            {
                waveTimer = 0;
                SpawnCurrentWave();
            }
        }
        else
        {
            waveTimer = 0;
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
    /// This function will spawn all the enemy boats of the current wave.
    /// Then it will increase the current wave index.
    /// 
    /// </summary>
    public void SpawnCurrentWave()
    {
        WaveConfig currentLevelWaveConfig = GetWaveConfig();
        if(currentLevelWaveConfig == null) return;

        // IF NO THERE IS NO ENEMY IN CURRENT WAVE --> SPAWN NEW WAVE
        if(currentWaveTracker.Count <= 0) 
        {
            List<Wave> currentWaves = currentLevelWaveConfig.waves;
            if(currentWaves.Count<=0) return;                           // IF NO WAVES
            if(currentWaveIndex >= currentWaves.Count) return;          // IF WAVE INDEX EXCEED
            Wave currentWave = currentWaves[currentWaveIndex];
            
            for(int j = 0; j<currentWave.enemyBoats.Count; j++)
            {
                WaveEntry enemyEntry = currentWave.enemyBoats[j];
                SpawnBoat(enemyEntry.EnemyPrefab, enemyEntry.prefabId);
            }
            currentWaveIndex++; // INCREASE WAVE INDEX AFTER SPAWNNING ALL THE ENEMIES 
        }
    }
    //------------------------------------------------------------------------------------------------------------------------------------







    //------------------------------------------------------------------------------------------------------------------------------------
    /// <summary>
    //  This function will spawn any moving boat behind the player boat, as well as add the boat object to the object tracker 
    //  so that in future, If any boat gets destroyed, then it can be easily removed from the tracker list.
    /// </summary>
    /// <param name="boatPrefab"></param>
    /// <param name="trackerId"></param>
    private void SpawnBoat(GameObject boatPrefab, int trackerId)
    {   
        if(PlayerBoatMotor.Current == null) return;

        //PLAYER BOAT'S Z AND X POSITOINS
        float playerBoatPosZ = PlayerBoatMotor.Current.transform.position.z - spawnBehindOffset;
        int randomX = Random.Range(1,3);
        float boatRandomPosX = PlayerBoatMotor.Current.transform.position.x - (randomX == 1? sidePosistionOffset : -sidePosistionOffset);
        GameObject spawnnedBoat = Instantiate(boatPrefab);
        spawnnedBoat.transform.position = new Vector3(boatRandomPosX, 0, playerBoatPosZ);
        AddEnemyToTracker(spawnnedBoat, trackerId);   //ADD TO TRACKER
    }
    //------------------------------------------------------------------------------------------------------------------------------------







    //------------------------------------------------------------------------------------------------------------------------------------
    /// <summary>
    ///  ----- ADD AND REMOVE ENEMY TO TRACKER ----
    /// </summary>
    /// <param name="id"></param>
    // REMOVE ENEMY FROM TRACKER ON DEATH OF ENEMY
    private void RemoveEnemyFromTracker(int id)
    {
       for(int i = 0; i<currentWaveTracker.Count; i++)
        {
            if(currentWaveTracker[i].objectId == id)
            {
                currentWaveTracker.RemoveAt(i);
                return;
            }
        }
       
    }

    void OnEnemyDied(EnemyDied e)
    {
        RemoveEnemyFromTracker(e.Id);
    }

    private void AddEnemyToTracker(GameObject spawnnedBoatRef, int id)
    {
        currentWaveTracker.Add(new ObjectTracker(spawnnedBoatRef, id));
        spawnnedBoatRef.GetComponent<EnemyBoat>().Init(id);
    }
    //------------------------------------------------------------------------------------------------------------------------------------






    //------------------------------------------------------------------------------------------------------------------------------------
    private void CleanupEnemies()
    {
        activateSpawn = false;
        for(int i = 0; i<currentWaveTracker.Count; i++)
        {
            if(currentWaveTracker[i].gameObject != null)
            {
                Destroy(currentWaveTracker[i].gameObject);
            }
        }
        currentWaveTracker.Clear();
        currentWaveIndex = 0;
    }

    private WaveConfig GetWaveConfig()
    {
        if(LevelManager.Instance == null || LevelManager.Instance.CurrentConfig == null) return null;
        return LevelManager.Instance.CurrentConfig.waveConfig;
    }

}