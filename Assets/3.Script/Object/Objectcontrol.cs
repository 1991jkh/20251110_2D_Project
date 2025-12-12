using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Objectcontrol : MonoBehaviour, IHoverInfo
{
    [SerializeField] protected Resourcedata data;

    protected float currentHP;

    [SerializeField] public Tilemap groundtile;

    private Collider2D col;

    public string getname() => data.resourcename;
    public Sprite getsprite() => data.resourcesprite;
    public float getcurrentHP() => currentHP;
    public float getmaxHP() => data.maxHP;



    protected virtual void Awake()
    {//public 사용시 awake가 1회가 아니라 여러번 실행될 가능성이 있어 protected로 자식만 호출하는게 안전 
        if (data != null)
        {
            currentHP = data.maxHP;
        }
        else
        {//inspector 창에서 연결 안됐을 시
            Debug.Log("objectctrl.cs resourcedata not connected");
        }
        if (groundtile == null)
        {
            groundtile = FindAnyObjectByType<Tilemap>();
            if (groundtile == null)
            {
                Debug.Log("tilemap not found");
            }
        }
        if (col == null)
        {
            col = GetComponent<Collider2D>();
        }
    }

    public virtual void takedamage(float damage)
    {
        currentHP -= damage;
        Debug.Log($"{currentHP}");
        if (currentHP <= 0f)
        {
            died();
            return;
        }
        //if (!isStandingonground())
        //{
        //    died();
        //}
    }

    public virtual void died()
    {
        if (data != null && data.dropPrefab != null)
        {
            int dropamount = data.dropamount;
            for (int i = 0; i < dropamount; i++)
            {
                GameObject dropitem = ObjectPoolmanager.Instance.Getobject(data.dropPrefab);
                if (dropitem != null)
                {
                    Vector2 dropposition = (Vector2)transform.position + new Vector2(0f, 3f);
                    dropitem.transform.position = dropposition;
                    dropitem.SetActive(true);
                }
            }
        }

        if (ObjectPoolmanager.Instance != null)
        {
            ObjectPoolmanager.Instance.StartCoroutine(ObjectPoolmanager.Instance.respawnafterdelay(this, data.respawntime));
        }
        gameObject.SetActive(false);
    }


    public virtual void respawn()
    {
        Vector2 checksize = new Vector2(0.8f, 0.8f);

        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, checksize, 0f);

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Structure") || hit.CompareTag("Storage"))
            {
                return;
            }
            if (hit.CompareTag("Player"))
            {

            }
        }
        if (data != null)
        {
            currentHP = data.maxHP;
        }

        gameObject.SetActive(true);
    }

    public bool isStandingonground()
    {
        float minX = col.bounds.min.x;
        float maxX = col.bounds.max.x;

        float bottomY = col.bounds.min.y + 0.5f;

        for (float x = minX; x <= maxX; x += 5f)
        {
            Vector3Int cell = groundtile.WorldToCell(new Vector3(x, bottomY, 0));
            if (groundtile.GetTile(cell) != null) return true;
        }

        return false;

        //Vector3 below = new Vector3(transform.position.x, bottomY - 1f, 0f);

        //Vector3Int cell = groundtile.WorldToCell(below);
        //TileBase tile = groundtile.GetTile(cell);

        //return tile != null;

        //if(groundtile == null)
        //{
        //    return false;
        //}

        //Vector3 belowPos = transform.position + Vector3.down * 1f;
        //Vector3Int cell = groundtile.WorldToCell(belowPos);

        //return groundtile.GetTile(cell) != null;
    }
}
