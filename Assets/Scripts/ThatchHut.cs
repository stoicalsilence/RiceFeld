using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThatchHut : MonoBehaviour
{
    public GameObject unitToSpawn;

    public GameObject spawnedUnit;

    public Transform spawnPos;

    private void Start()
    {
        spawnedUnit = Instantiate(unitToSpawn, spawnPos.position, Quaternion.identity);
    }

    public void SpawnUnit()
    {
        spawnedUnit = Instantiate(unitToSpawn, spawnPos.position, Quaternion.identity);
    }

    public void CheckForRespawn()
    {
        if(spawnedUnit == null)
        {
            SpawnUnit();
        }
    }
}
