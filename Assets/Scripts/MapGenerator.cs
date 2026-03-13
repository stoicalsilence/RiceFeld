using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [Header("Map Size")]
    public int width = 50;
    public int height = 50;

    [Header("Tile Prefabs (Scale 10x1x10)")]
    public GameObject mudTile;
    public GameObject grassTile;
    public GameObject waterTile;
    public GameObject mountainTile;

    [Header("Base Tile Weights (Global Frequency)")]
    public float mudWeight = 3f;
    public float grassWeight = 3f;
    public float waterWeight = 1f;      // Lower = less water
    public float mountainWeight = 0.5f; // Interior mountains only

    [Header("Generation Settings")]
    [Range(0f, 10f)]
    public float neighborInfluence = 4f;

    private TileType[,] map;

    public GameElementsSpawner gameElementsSpawner;

    private enum TileType
    {
        Mud,
        Grass,
        Water,
        Mountain
    }

    void Start()
    {
        GenerateMap();

        gameElementsSpawner.SpawnSingleHutOnRandomGrassTile();
    }

    void GenerateMap()
    {
        map = new TileType[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                TileType selectedTile;

                // Border = always mountain
                if (IsBorder(x, z))
                {
                    selectedTile = TileType.Mountain;
                }
                else
                {
                    selectedTile = GetWeightedTile(x, z);
                }

                map[x, z] = selectedTile;
                SpawnTile(selectedTile, x, z);
            }
        }
    }

    bool IsBorder(int x, int z)
    {
        return x == 0 || z == 0 || x == width - 1 || z == height - 1;
    }

    TileType GetWeightedTile(int x, int z)
    {
        Dictionary<TileType, float> weights = new Dictionary<TileType, float>()
        {
            { TileType.Mud, mudWeight },
            { TileType.Grass, grassWeight },
            { TileType.Water, waterWeight },
            { TileType.Mountain, mountainWeight }
        };

        // Neighbor influence (left + bottom)
        if (x > 0)
        {
            TileType left = map[x - 1, z];
            weights[left] += neighborInfluence;
        }

        if (z > 0)
        {
            TileType bottom = map[x, z - 1];
            weights[bottom] += neighborInfluence;
        }

        return GetRandomWeightedTile(weights);
    }

    TileType GetRandomWeightedTile(Dictionary<TileType, float> weights)
    {
        float totalWeight = 0f;

        foreach (var pair in weights)
            totalWeight += pair.Value;

        float randomValue = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (var pair in weights)
        {
            cumulative += pair.Value;
            if (randomValue <= cumulative)
                return pair.Key;
        }

        return TileType.Grass; // Fallback
    }

    void SpawnTile(TileType type, int x, int z)
    {
        GameObject prefab = null;

        switch (type)
        {
            case TileType.Mud: prefab = mudTile; break;
            case TileType.Grass: prefab = grassTile; break;
            case TileType.Water: prefab = waterTile; break;
            case TileType.Mountain: prefab = mountainTile; break;
        }

        Vector3 position = new Vector3(x * 10f, 0f, z * 10f);
        Instantiate(prefab, position, Quaternion.identity, transform);
    }
}