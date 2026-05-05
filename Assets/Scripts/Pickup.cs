using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    //public string type;

    //public float amount = 1f;

    public void OnPickup(Player player)
    {
        /*if (type == "heal")
        {
            player.health += amount;
        }

        if (type == "scrap")
        {
            //player.scrap += amount;
        }*/

        if( !player.energized ) {
            player.energized = true;
            Destroy(gameObject);
        }
    }
}
