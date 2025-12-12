using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StorageslotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI amounttext; // textmeshpro = for 3d , tmproUGUI = for2d
    private int index;
    private Storagemanager ui;

    public void setslot(StorageSlot slot, int index, Storagemanager ui)
    {
        this.index = index;
        this.ui = ui;

        if(slot.isEmpty)
        {
            icon.enabled = false;
            amounttext.text = "";
        }
        else
        {
            icon.enabled = true;
            icon.sprite = slot.item.itemsprite;
            amounttext.text = $"X"+slot.amount.ToString();
        }
    }

    public void onclick()
    {
        ui.whenslotclick(index);
    }
}
