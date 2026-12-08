using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.UIElements;
using UnityEngine;

public class ItemScript : MonoBehaviour
{
    public ItemData item;
    // Start is called before the first frame update
    public StatusScript.Stats stat1;
    public StatusScript.Stats stat2;

    public string itemName;
    public float statAmt;
    public float statAmt2;


    void Start() //for easy to see stats
    {
        itemName = item.itemName;
        stat1 = item.stat1;
        statAmt = item.statAmt;
        stat2 = item.stat2;
        statAmt2 = item.statAmt2;  
    }

    public void OnPickup(ref Collision2D _player)
    {
        switch (stat1)
        {
            case StatusScript.Stats.None:
                break;

            case StatusScript.Stats.ammoSize:
                _player.gameObject.GetComponent<PlayerScript>().maxAmmo += (int)statAmt;
                break;

            default:
                Debug.Log("ADD THAT ITEM / default");
                break;
        }

        Destroy(gameObject);
    }

}
