using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class Map : MonoBehaviour
{
    public BiomePreset[] biomes;
    public GameObject tilePrefab;

    [Header("Dimensions")]
    public int width = 50;
    public int height = 50;
    public float scale = 1.0f;
    public Vector2 offset;
    
    [Header("Height Map")]
    public Wave[] heightWaves;
    public float[,] heightMap;

    [Header("Moisture Map")]
    public Wave[] moistureWaves;
    public float[,] moistureMap;

    [Header("Heat Map")]
    public Wave[] heatWaves;
    public float[,] heatMap;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateMap();
    }


    public class BiomeTempData
    {
        public BiomePreset biome;

        public BiomeTempData(BiomePreset preset)
        {
            biome = preset;
        }
        public float GetDiffValue (float height, float moisture, float heat)
        { 
            return (height - biome.minHeight) + (moisture - biome.minMoisture) + (heat - biome.minHeat);
        }
    }

    void GenerateMap()
    {
        heightMap = NoiseGenerator.Generate(width, height, scale, heightWaves, offset);

        moistureMap = NoiseGenerator.Generate(width, height, scale, moistureWaves, offset);

        heatMap = NoiseGenerator.Generate(width, height, scale, heatWaves, offset);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                GameObject tile = Instantiate(tilePrefab, new Vector3(x, y, 0), Quaternion.identity);
                tile.GetComponent<SpriteRenderer>().sprite = GetBiome(heightMap[x, y], moistureMap[x, y], heatMap[x, y]).GetTleSprite();

            }
        }
    }

    BiomePreset GetBiome(float height, float moisture, float heat) // Checks the height, moisture and heat values against the biome presets and returns the most suitable biome for the given conditions
    {
        BiomePreset biomeToReturn = null;

        List<BiomeTempData> biomeTemp = new List<BiomeTempData>();
        foreach (BiomePreset biome in biomes)
        {
            if (biome.MatchConditions(height, moisture, heat))
            {
                biomeTemp.Add(new BiomeTempData(biome));
            }
        }
        float curVal = 0.0f;
        foreach (BiomeTempData biome in biomeTemp)
        {
            if (biomeToReturn == null)
            {
                biomeToReturn = biome.biome;
                curVal = biome.GetDiffValue(height, moisture, heat);
            }
            else
            {
                if (biome.GetDiffValue(height, moisture, heat) < curVal)
                {
                    biomeToReturn = biome.biome;
                    curVal = biome.GetDiffValue(height, moisture, heat);
                }
            }
        }
        if (biomeToReturn == null)
            { 
            biomeToReturn = biomes[0]; 
        }
        return biomeToReturn;
    }
}
