using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StorageSlot
{
    public Itemdata item;
    public int amount;

    public bool isEmpty => item == null || amount <= 0;
}
public class Storage : MonoBehaviour
{
    public StorageSlot[] slots = new StorageSlot[7];
    public bool Additem(Itemdata data, int amount)
    {
        for (int i=0;i<slots.Length;i++)
        {
            if(!slots[i].isEmpty && slots[i].item == data)
            {
                slots[i].amount += amount;
                return true;
            }
            else if(slots[i].isEmpty)
            {
                slots[i].item = data;
                slots[i].amount = amount;
                Debug.Log($"{data},{amount}");
                return true;
            }
        }
        return false;
    }
    public bool takeitem(int slotindex)
    {
        if(slotindex<0 || slotindex >= slots.Length)
        {
            return false;
        }
        if(slots[slotindex].isEmpty)
        {
            return false;
        }
        slots[slotindex].amount--;
        if(slots[slotindex].amount<=0)
        {
            slots[slotindex].item = null;
        }
        return true;

    }
}
