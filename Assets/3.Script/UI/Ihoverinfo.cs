using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IHoverInfo//Interface Hover(마우스오버)
{
    string getname();
    Sprite getsprite();
    float getcurrentHP();
    float getmaxHP();
}
