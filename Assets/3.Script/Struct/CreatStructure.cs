using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreatStructure : MonoBehaviour
{
    public StructureData structuredata;

    public void onclick()
    {
        Playerinteraction player = FindAnyObjectByType<Playerinteraction>();
        if (player != null)
        {
            player.setbuilingmode(structuredata);
            UImanager.instance.closeallpanel();
        }
    }
}
