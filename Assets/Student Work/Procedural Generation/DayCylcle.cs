using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.VFX;

public class DayCylcle : MonoBehaviour
{
    [SerializeField] private Light2D globalLight;  
    [SerializeField] private float dayDuration = 60f; 
    [SerializeField] private float minIntensity = 0.2f; 
    [SerializeField] private float maxIntensity = 1f;
    [SerializeField] private float enemySpawnIntensity = 0.4f;
    GameObject[] enemySpawners;
    [SerializeField] private GameObject enemyPrefab;
    GameObject[] spawnedEnemies;
    private float timer = 1f;
    private bool enemiesSpawned = false;

    void Update()
    {
        if (globalLight == null) // Check if the globalLight reference is assigned
        { 
            return; 
        }

        timer += Time.deltaTime;
        if (timer > dayDuration) // Reset the timer to loop the day-night cycle
        {
            timer -= dayDuration; 
        }

        float t = timer / dayDuration;

        globalLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, Mathf.PingPong(t * 2f, 1f)); // Adjusts the intensity using the timer and the ping pong function for a smooth day-night transition
        if (globalLight.intensity<= enemySpawnIntensity && !enemiesSpawned) // Spawns enemies when the light intensity is below the specified threshold and ensures they are only spawned once until the intensity goes back up
        {
            spawnEnemies();
            enemiesSpawned = true;
        }
        else if (globalLight.intensity>=enemySpawnIntensity && enemiesSpawned) // Clears enemies when the light intensity goes back above the threshold and ensures they are only cleared once until the intensity goes back down
        {
            ClearEnemies();
            enemiesSpawned = false;
        }
    }

    void spawnEnemies() 
    {

        FindAllEnemySpawners();
        spawnedEnemies = new GameObject[enemySpawners.Length];
        for (int i = 0; i < enemySpawners.Length; i++)
        {
            if (enemySpawners[i] != null)
            {
                spawnedEnemies[i] = Instantiate(enemyPrefab, enemySpawners[i].transform.position, Quaternion.identity);
            }
        }
    }
    void ClearEnemies()
    {
        if (spawnedEnemies == null) return;

        for (int i = 0; i < spawnedEnemies.Length; i++)
        {
            if (spawnedEnemies[i] != null)
            {
                Destroy(spawnedEnemies[i]);
            }
        }

        spawnedEnemies = null;

    }
    void FindAllEnemySpawners() 
    {
        enemySpawners = GameObject.FindGameObjectsWithTag("EnemySpawner");
    }
}
