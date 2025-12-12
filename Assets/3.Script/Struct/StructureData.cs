using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Structure Data", menuName = "Game/Structure Data")]
public class StructureData : ScriptableObject, IHoverInfo
{
    public string structname;
    public Sprite structicon;
    public float maxHP;
    public GameObject Structureprefab;
    public Vector2Int size;

    public string getname() => structname;
    public Sprite getsprite() => structicon;
    public float getcurrentHP() => maxHP;
    public float getmaxHP() => maxHP;

    [System.Serializable]
    public class requirement
    {
        public Itemdata item;
        public int amount;
    }
    public requirement[] buildrequirements;
}
