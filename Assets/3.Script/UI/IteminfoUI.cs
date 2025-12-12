using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using TMPro;

public class IteminfoUI : MonoBehaviour
{
    [SerializeField] private Cursor cursor;
    [SerializeField] private Image iconimage;
    [SerializeField] private TextMeshProUGUI nametext;
    [SerializeField] private Text hptext;

    private Tilemap tilemap;
    private Tilemanager tilemanager;
    private IHoverInfo hovertarget;
    private IHoverInfo lasttarget;

    private CanvasGroup canvasgroup;

    private void Awake()
    {
        tilemanager = FindAnyObjectByType<Tilemanager>();
        if(tilemanager!= null)
        {
            tilemap = tilemanager.targettile;
        }
        else
        {
            Debug.Log("tilemanager component not found");
        }
        canvasgroup = GetComponent<CanvasGroup>();
        if(canvasgroup == null)
        {
            Debug.Log("canvasgroup not found");
        }
    }

    private void Update()
    {
        updatehoverinfo();
    }

    private void updatehoverinfo()
    {
        Vector3 targetPos = cursor.highlightworldPos;

        Collider2D[] hits = Physics2D.OverlapBoxAll(targetPos, new Vector2(6f, 6f), 0);
        hovertarget = null;
        lasttarget = null;

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<IHoverInfo>(out var info))
            {
                hovertarget = info;
                break;
            }
            if (hit.CompareTag("Ground"))
            {
                Vector3Int cellPos = tilemap.WorldToCell(targetPos);
                Resourcedata tiledata = tilemanager.gettiledata(cellPos);
                float hp = tilemanager.gettilecurrentHP(cellPos);

                if(tiledata != null)
                {
                    hovertarget = new Tilehoverinfo(tiledata, hp);
                    break;
                }
            }
        }
        if (hovertarget == null)
        {
            hideUI();
            if(canvasgroup != null)
            {
                canvasgroup.alpha = 0f;
            }
        }
        else
        {
            showUI(hovertarget);
            if(canvasgroup != null)
            {
                canvasgroup.alpha = 1f;
            }
        }
        lasttarget = hovertarget;
    }
    private void showUI(IHoverInfo info)
    {
        nametext.text = info.getname();
        iconimage.sprite = info.getsprite();

        if (info.getmaxHP() > 0)
        {
            hptext.text = $"{info.getcurrentHP()}/{info.getmaxHP()}";
        }
        else
        {
            hptext.text = "";
        }
    }
    private void hideUI()
    {
        nametext.text = "";
        iconimage.sprite = null;
        hptext.text = "";
    }
}
