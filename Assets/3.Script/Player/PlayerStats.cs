using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{

    [SerializeField] public int strength = 3;
    [SerializeField] public int dexterity = 3;
    [SerializeField] public int intelligence = 3;

    public float gatheringdamage
    {
        get
        {
            return 10f + strength;
        }
    }
    public float buildingHPamount
    {
        get
        {
            return 10f + dexterity;
        }
    }
    //public float combatdamage
    //{
    //    get
    //    {
    //        return  UnityEngine.Random.Range(strength, 2 * strength);
    //
    //    }
    //}
    public int howmanypick
    {
        get
        {
            return  strength;
        }
    }
}
