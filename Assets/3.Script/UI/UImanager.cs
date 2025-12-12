using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UImanager : MonoBehaviour
{
    public static UImanager instance;

    [SerializeField] GameObject menupanel;
    [SerializeField] GameObject structurepanel;
    [SerializeField] GameObject structureinfopanel;

    [SerializeField] CanvasGroup structureinfoCG;
    [SerializeField] TextMeshProUGUI nametext;
    [SerializeField] TextMeshProUGUI HPtext;
    [SerializeField] Image iconimage;
    [SerializeField] TextMeshProUGUI requiretext;
    [SerializeField] Image[] requireimage;
    [SerializeField] TextMeshProUGUI[] requireamounttext;

    private void Awake()
    {
        instance = this;
        structureinfoCG.alpha = 0f;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            closeallpanel();
        }
    }

    public void openmultipanel(GameObject[] panels)
    {
        closeallpanel();
        foreach (var panel in panels)
        {
            panel.SetActive(true);
        }
    }
    public void closeallpanel()
    {
        menupanel.SetActive(false);
        structurepanel.SetActive(false);
        structureinfopanel.SetActive(false);
    }

    public void showstructureinfo(StructureData data, float currentHP)
    {
        nametext.text = $"Name : {data.structname}";
        iconimage.sprite = data.structicon;

        if (currentHP < 0)
        {
            currentHP = data.maxHP;
        }
        HPtext.text = $"HP : {currentHP}/{data.maxHP}";

        for (int i = 0; i < requireimage.Length; i++)
        {
            if (i < data.buildrequirements.Length)
            {
                requireimage[i].gameObject.SetActive(true);
                requireamounttext[i].gameObject.SetActive(true);

                requireimage[i].sprite = data.buildrequirements[i].item.itemsprite;
                requireamounttext[i].text = $"X{data.buildrequirements[i].amount.ToString()}";
            }
            else
            {
                requireimage[i].gameObject.SetActive(false);
                requireamounttext[i].gameObject.SetActive(false);
            }
        }
        structureinfoCG.alpha = 1f;
    }
    public void hidestructureinfo()
    {
        structureinfoCG.alpha = 0f;
    }
}
