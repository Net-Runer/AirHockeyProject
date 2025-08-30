using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZoneScript : MonoBehaviour
{
    public bool player_in;
    public bool puck_in;

    // Update is called once per frame
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            player_in = true;
        if (other.CompareTag("Puck"))
            puck_in = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            player_in = false;
        if (other.CompareTag("Puck"))
            puck_in = false;
    }

}
