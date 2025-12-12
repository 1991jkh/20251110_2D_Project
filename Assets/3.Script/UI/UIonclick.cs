using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIonclick : MonoBehaviour
{
    [SerializeField] private GameObject[] paneltopen;

    public void onclick()
    {
        UImanager.instance.openmultipanel(paneltopen);
    }

}
