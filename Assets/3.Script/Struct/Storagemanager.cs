using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Storagemanager : MonoBehaviour
{
    [SerializeField] private Storage storage;
    [SerializeField] private GameObject panel;
    [SerializeField] private StorageslotUI[] slotUI;
    [SerializeField] private Playerinteraction interaction;


    public bool isOpen { get; private set; } = false;

    public void open(Storage target)
    {
        storage = target;
        isOpen = true;
        panel.SetActive(true);
        refreshitem();
    }

    public void close()
    {
        isOpen = false;
        panel.SetActive(false);
    }

    public void refreshitem()
    {
        for(int i=0; i< slotUI.Length;i++)
        {
            slotUI[i].setslot(storage.slots[i], i, this);
        }
    }

    public void whenslotclick(int index)
    {
        var slot = storage.slots[index];
        Itemdata data = slot.item;
        if(storage.takeitem(index))
        {
            refreshitem();
            if(data != null)
            {
                GameObject item = ObjectPoolmanager.Instance.Getobject(data.prefab);
                item.SetActive(true);
                interaction.pickupitem(item.GetComponent<Collider2D>());
            }
        }
    }
}
