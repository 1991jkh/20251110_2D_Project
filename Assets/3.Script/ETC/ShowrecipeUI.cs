using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShowrecipeUI : MonoBehaviour
{
    [SerializeField] GameObject slotPrefab;
    [SerializeField] Transform slotParent;

    private class recipeslot
    {
        public Image icon;
        public TextMeshProUGUI text;
    }

    private List<recipeslot> slots = new List<recipeslot>();

    public void initialize(StructureData data, int[] currentamount)
    {
        foreach (Transform child in slotParent)
        {
            Destroy(child.gameObject);
        }
        slots.Clear();

        for(int i=0;i<data.buildrequirements.Length;i++)
        {
            GameObject gameobj = Instantiate(slotPrefab, slotParent);
            Image iconimg = gameobj.GetComponent<Image>();
            TextMeshProUGUI amounttxt = gameobj.GetComponentInChildren<TextMeshProUGUI>();

            if (iconimg != null)
            {
                iconimg.sprite = data.buildrequirements[i].item.itemsprite;
            }
            recipeslot slot = new recipeslot { icon = iconimg, text = amounttxt };
            slots.Add(slot);
        }
        updatedisplay(data, currentamount);
    }


    public void updatedisplay(StructureData data, int[] currentamount)
    {
        for(int i=0;i<slots.Count;i++)
        {
            int current = currentamount[i];
            int needed = data.buildrequirements[i].amount;


            if(slots[i].text != null)
            {
                slots[i].text.text = $"{current} / {needed}";
            }
            if(current<needed)
            {
                slots[i].text.color = Color.red;
            }
            else
            {
                slots[i].text.color = Color.white;
            }
        }
    }
}
