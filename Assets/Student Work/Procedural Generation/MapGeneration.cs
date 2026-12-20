using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class MapGeneration : MonoBehaviour
{
//    [SerializeField] Sprite Water;
//  [SerializeField] Sprite Ground;


    [SerializeField] private Tilemap GroundTilemap;
    [SerializeField] private Tilemap WaterTilemap;
    [SerializeField] private TileBase groundTile;
    [SerializeField] private TileBase waterTile;
    [SerializeField] private GameObject Tree;
    [SerializeField] private GameObject Rock;
    [SerializeField] private GameObject enemySpawn;
    [SerializeField] private float spawnChance = 0.01f;

    public bool useFixedSeed = false;
    public int fixedSeed = 222222;
    [SerializeField] private GameObject[] ObjecteSeclection;

    [Header("Dimensions")]
    public int width = 100;
    public int height = 100;
    public float scale = 0.3f;
    public Wave[] wave;
    public Vector2 offset;

    public float threshold = 0.5f;
    public GameObject groundPrefab;
    public GameObject waterPrefab;

    //public GameObject waterPrefab;

    public float[,] noiseMap;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (useFixedSeed)
        {
            wave[0].seed = fixedSeed;
            noiseMap = NoiseGenerator.Generate(width, height, scale, wave, offset);

            BuildTerrain();
            Debug.Log("Using fixed seed: " + fixedSeed);
        }
        else
        { 
        wave[0].seed = getSeed.SeedValue;
        noiseMap = NoiseGenerator.Generate(width, height, scale, wave, offset);

        BuildTerrain();
            Debug.Log("Using random seed: " + getSeed.SeedValue);
        } 
    
    }

    /// <summary>
    /// gets random object from array of objects to be placed on the map
    /// </summary>
    /// <returns></returns>
    GameObject getRandom() // Selects a random object from the array
    {         
        int index = Random.Range(0, ObjecteSeclection.Length);
        GameObject GameObjectIndex = ObjecteSeclection[index];
        //Instantiate(ObjecteSeclection[index]);
        return GameObjectIndex;
    }

    /// <summary>
    /// Builds the terrain based on the noise map which are placed on the tilemaps.
    /// </summary>
    void BuildTerrain() 
    {

        GroundTilemap.ClearAllTiles();
        WaterTilemap.ClearAllTiles();
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {

                int block = 0;
                Vector3 position = new Vector3(x, y, 0);
                if (noiseMap[x, y] < threshold)
                {
                    block = 0;
                }
                else if (noiseMap[x, y] >= threshold)
                {
                    block = 1;  
                }
                if (block == 1)
                {
                    GroundTilemap.SetTile(new Vector3Int(x, y, 0), groundTile);
                    
                    placeFoliage(position);
                    placeEnemySpawn(position);
                    


                }
                else if (block == 0)
                {
                    WaterTilemap.SetTile(new Vector3Int(x, y, 0), waterTile);

                }
            }
        }
    }
    /// <summary>
    /// Places the random object on the map
    /// </summary>
    /// <param name="position"></param>
    void placeFoliage(Vector3 position) 
    {
        GameObject randomIndex = getRandom();
        if (randomIndex == null)
        {
            return;
        }
        else
        {
            GameObject foliage = Instantiate(randomIndex, position, Quaternion.identity);
        }
    }
    int spawnedAmount = 0;
    void placeEnemySpawn(Vector3 position)
    {
        if (spawnedAmount >= 4)
            return;

        // Random chance check
        float roll = Random.value; // Random.value is 0 to 1
        if (roll <= spawnChance)
        {
            Instantiate(enemySpawn, position, Quaternion.identity);
            spawnedAmount++;

        }
        else
        {
            return;
        }
    }
}

