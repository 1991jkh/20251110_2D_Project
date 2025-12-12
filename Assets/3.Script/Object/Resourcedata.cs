using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;


[CreateAssetMenu(fileName = "New Resource Data", menuName = "Game/Resource Data")]
public class Resourcedata : ScriptableObject, IHoverInfo
{
    public string resourcename;
    public TileBase targettile;
    public Sprite resourcesprite;
    public Resourcetype type;
    public float maxHP;
    public GameObject dropPrefab;
    public int dropamount = 3;
    public float respawntime;//분단위로 설정해놓음

    public string getname() => resourcename;
    public Sprite getsprite() => resourcesprite;
    public float getcurrentHP() => maxHP;
    public float getmaxHP() => maxHP;
}
