using Unity.Collections;
using UnityEngine;

public static class NoiseGenerator
{
    public static float[,] Generate(int width, int height, float scale, Wave[] waves, Vector2 offset) // Generates a 2D noise map based on multiple waves
    {
        float[,] noiseMap = new float[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {

                float sampleX = (float)x * scale + offset.x;
                float sampleY = (float)y * scale + offset.y;
                float normalization = 0.0f;
                foreach (Wave wave in waves)
                {

                    noiseMap[x, y] += wave.amplitude * Mathf.PerlinNoise(sampleX * wave.frequency + wave.seed, sampleY * wave.frequency + wave.seed);

                    normalization += wave.amplitude;
                }

                noiseMap[x, y] /= normalization;
            }
        }
        return noiseMap;
       
    }

    public enum BlockType : int
    {
        Empty = 0,  
        Ground = 1,
    }

    public static float[,] NormalizeTerrain(float[,] terrainMap, float mountainNormaliztionHeight, Vector2 position, float scale) // Normalizes the terrain based on height and position
    {
        int width = terrainMap.GetLength(0);
        int height = terrainMap.GetLength(1);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float sampleY = (float)y / height * scale;
                if ((sampleY + (position.y * scale)) < mountainNormaliztionHeight)
                {
                    terrainMap[x, y] = terrainMap[x, y] > 0.5f ? (int)BlockType.Ground : (int)BlockType.Empty;
                }
                else
                {
                    terrainMap[x, y] = (int)BlockType.Empty;
                }

            }
        }
        return terrainMap;
    }



}

[System.Serializable]
public class Wave
{
    public float seed;
    public float frequency;
    public float amplitude;


}