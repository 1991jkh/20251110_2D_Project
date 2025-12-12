using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item Data", menuName = "Game/Item Data")]
public class Itemdata : ScriptableObject, IHoverInfo
{
    public string itemname;
    public Sprite itemsprite;
    public GameObject prefab;

    public string getname() => itemname;
    public Sprite getsprite() => itemsprite;
    public float getcurrentHP() => 0;
    public float getmaxHP() => 0;

}
