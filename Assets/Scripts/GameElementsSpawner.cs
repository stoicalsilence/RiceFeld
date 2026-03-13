using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameElementsSpawner : MonoBehaviour
{
    [Header("Prefab Reference")]
    public GameObject shogunHutPrefab;
    public GameObject ricePaddyTilePrefab;

    [Header("Spawn Settings")]
    public float spawnY = 1f;
    public bool autoSpawnRicePaddy;

    public Player player;

    /// <summary>
    /// Finds all grass tiles, selects one at random,
    /// spawns a single Shogun Hut on it,
    /// then finds the nearest non-mountain tile.
    /// </summary>
    public void SpawnSingleHutOnRandomGrassTile()
    {
        if (shogunHutPrefab == null)
        {
            Debug.LogError("Shogun Hut Prefab is not assigned.");
            return;
        }

        Tile[] allTiles = FindObjectsOfType<Tile>();
        List<Tile> grassTiles = new List<Tile>();

        foreach (Tile tile in allTiles)
        {
            if (tile.isGrassTile)
            {
                grassTiles.Add(tile);
            }
        }

        if (grassTiles.Count == 0)
        {
            Debug.LogWarning("No grass tiles found in the scene.");
            return;
        }

        int randomIndex = Random.Range(0, grassTiles.Count);
        Tile chosenTile = grassTiles[randomIndex];

        Vector3 spawnPosition = new Vector3(
            chosenTile.transform.position.x + 5,
            spawnY,
            chosenTile.transform.position.z - 5
        );

        GameObject shogunHut = Instantiate(shogunHutPrefab, spawnPosition, Quaternion.identity);

        player.transform.position = new Vector3(
            shogunHut.transform.position.x,
            player.transform.position.y,
            shogunHut.transform.position.z - 20
        );

        if (autoSpawnRicePaddy)
        {
            Tile nearestTile = FindNearestNonMountainTile(
                shogunHut.transform.position,
                allTiles,
                chosenTile
            );

            Vector3 nearestTilePos = nearestTile.transform.position;

            if (nearestTile != null)
            {
                Destroy(nearestTile.gameObject);
                Instantiate(ricePaddyTilePrefab, nearestTilePos, Quaternion.identity);
            }
        }
    }

    private Tile FindNearestNonMountainTile(
        Vector3 referencePosition,
        Tile[] allTiles,
        Tile tileToExclude
    )
    {
        Tile nearest = null;
        float shortestDistance = Mathf.Infinity;

        foreach (Tile tile in allTiles)
        {
            if (tile == tileToExclude)
                continue;

            if (tile.isMountainTile)
                continue;

            float distance = Vector3.Distance(referencePosition, tile.transform.position);

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearest = tile;
            }
        }

        return nearest;
    }
}