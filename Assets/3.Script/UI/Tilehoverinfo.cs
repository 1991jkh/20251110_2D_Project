using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tilehoverinfo : IHoverInfo
{
    private Resourcedata data;
    private float currentHP;

    public Tilehoverinfo(Resourcedata data,float currenHP)
    {
        this.data = data;
        this.currentHP = currenHP;
    }


    public string getname() => data.type.ToString();
    public Sprite getsprite() => data.resourcesprite;
    public float getcurrentHP() => currentHP;
    public float getmaxHP() => data.maxHP;
}
