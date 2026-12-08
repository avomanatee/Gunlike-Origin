using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
[CreateAssetMenu ( fileName = "Item", menuName = "New Item" )]
public class ItemData : ScriptableObject
{


    public string itemName;

    public StatusScript.Stats stat1;
    public float statAmt;

    public StatusScript.Stats stat2;
    public float statAmt2;

}
