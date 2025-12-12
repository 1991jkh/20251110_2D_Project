using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Structureinfo : MonoBehaviour, IHoverInfo, IPointerEnterHandler, IPointerExitHandler
{
    public StructureData data;
    public float currentHP;
    public bool isCompleted = true;

    public int[] whatneedforbuild;

    [SerializeField] private GameObject recipecanvasobj;
    [SerializeField] private ShowrecipeUI recipeUI;
    private Playerinteraction player;

    public string getname() => data.structname;
    public Sprite getsprite() => data.structicon;
    public float getcurrentHP() => currentHP;
    public float getmaxHP() => data.maxHP;

    private void Awake()
    {
        if (data != null)
        {
            whatneedforbuild = new int[data.buildrequirements.Length];
        }
        player = FindAnyObjectByType<Playerinteraction>();
        if(player == null)
        {
            Debug.Log("player not found");
        }
    }

    private void Start()
    {
        if (isCompleted)
        {
            currentHP = data.maxHP;
            if(recipecanvasobj != null)
            {
                recipecanvasobj.SetActive(false);
            }
        }
        else
        {
            currentHP = 0;
            if(recipecanvasobj != null && recipeUI != null)
            {
                recipecanvasobj.SetActive(true);
                recipeUI.initialize(data, whatneedforbuild);
            }
            setcoloralpha(0.5f);
        }
    }

    public bool addneedstuff(Itemdata inputitem)
    {
        if (isCompleted)
        {
            return false;
        }
        for (int i = 0; i < data.buildrequirements.Length; i++)
        {
            if (data.buildrequirements[i].item == inputitem)
            {
                if (whatneedforbuild[i] < data.buildrequirements[i].amount)
                {
                    whatneedforbuild[i]+=player.currentholdamount;

                    if(recipeUI != null)
                    {
                        recipeUI.updatedisplay(data, whatneedforbuild);
                    }
                    if (UImanager.instance != null)
                    {
                        UImanager.instance.showstructureinfo(data, currentHP);

                        return true;
                    }
                }
            }
        }
        return false;
    }
    public void buildstructure(float amount)
    {
        if (isCompleted)
        {
            return;
        }
        if (!checkneedsfull())
        {
            Debug.Log("재료부족");
            return;
        }
        currentHP += amount;
        float progress = currentHP / data.maxHP;
        setcoloralpha(0.5f + (progress * 0.5f));

        if (currentHP > data.maxHP)
        {
            completsstructure();
        }
    }

    private bool checkneedsfull()
    {
        for (int i = 0; i < data.buildrequirements.Length; i++)
        {
            if (whatneedforbuild[i] < data.buildrequirements[i].amount)
            {
                return false;
            }
        }
        return true;
    }

    private void completsstructure()
    {
        currentHP = data.maxHP;
        isCompleted = true;
        setcoloralpha(1f);

        if(recipecanvasobj != null)
        {
            recipecanvasobj.SetActive(false);
        }
    }

    private void setcoloralpha(float alpha)
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr)
        {
            Color c = sr.color;
            c.a = alpha;
            sr.color = c;
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        UImanager.instance.showstructureinfo(data, currentHP);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        UImanager.instance.hidestructureinfo();
    }


}
