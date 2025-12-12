using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Iteminfo : MonoBehaviour, IHoverInfo
{
    public Itemdata data;

    public string getname() => data.itemname;
    public Sprite getsprite() => data.itemsprite;
    public float getcurrentHP() => 0;
    public float getmaxHP() => 0;

}
