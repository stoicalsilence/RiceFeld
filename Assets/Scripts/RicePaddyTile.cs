using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RicePaddyTile : MonoBehaviour
{
    public Player player;
    public void Start()
    {
        player = FindObjectOfType<Player>();

        InvokeRepeating(nameof(GainRice), 2, 2);
    }

    public void GainRice()
    {
        player.riceAmount += 2;
    }
}
