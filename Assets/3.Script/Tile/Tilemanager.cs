using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;


[System.Serializable]
public class Tilestate
{
    public int currentHP;
    public bool isDestroyed = false;

    public Resourcedata originaldata;

    public Tilestate(Resourcedata data)
    {
        this.originaldata = data;
        this.currentHP = (int)data.maxHP;
    }
}
public class Tilemanager : MonoBehaviour
{
    public Tilemap targettile;
    [SerializeField] PlayerStats playerstats;


    public List<Resourcedata> resourcedatalist;
    //tilebase asset -> resourcedata asset
    private Dictionary<TileBase, Resourcedata> tiletypetodata = new Dictionary<TileBase, Resourcedata>();
    //vector3int cell -> tilestate
    private Dictionary<Vector3Int, Tilestate> tilestateinPos = new Dictionary<Vector3Int, Tilestate>();

    private void Awake()
    {
        foreach (var data in resourcedatalist)
        {
            if (data.targettile != null)
            {
                tiletypetodata.Add(data.targettile, data);
            }
        }
    }

    public void interactwithtile(Vector3 worldPos, float damage)
    {
        Vector3Int cellPos = targettile.WorldToCell(worldPos);
        TileBase hittile = targettile.GetTile(cellPos);

        if (hittile == null)
        {
            return;
        }
        if (tiletypetodata.TryGetValue(hittile, out Resourcedata originalData))
        {
            if (!tilestateinPos.ContainsKey(cellPos))
            {
                tilestateinPos[cellPos] = new Tilestate(originalData);
            }
            Tilestate state = tilestateinPos[cellPos];
            state.currentHP -= (int)damage;
            Debug.Log($"{state.currentHP}");

            if (state.currentHP <= 0)
            {
                DestroyTile(cellPos, originalData);
            }
        }
    }

    private void DestroyTile(Vector3Int cellPos, Resourcedata data)
    {
        targettile.SetTile(cellPos, null);


        tilestateinPos.Remove(cellPos);

        if (data.dropPrefab != null)
        {
            int dropamount = data.dropamount;
            for (int i = 0; i < dropamount; i++)
            {
                GameObject dropitem = ObjectPoolmanager.Instance.Getobject(data.dropPrefab);

                if (dropitem != null)
                {
                    Vector3 droppoint = targettile.GetCellCenterWorld(cellPos);

                    Vector2 dropPos = (Vector2)droppoint + new Vector2(0f, 3f);

                    dropitem.transform.position = dropPos;
                    dropitem.SetActive(true);
                }
            }
        }
    }

    public Resourcedata gettiledata(Vector3Int tilePos)
    {
        if(tilestateinPos.TryGetValue(tilePos,out Tilestate state))
        {
            return state.originaldata;
        }
        TileBase tile = targettile.GetTile(tilePos);
        if(tile != null && tiletypetodata.TryGetValue(tile, out Resourcedata data))
        {
            return data;
        }
        return null;
    }
    public Tilestate gettilestate(Vector3Int tilePos)
    {
        tilestateinPos.TryGetValue(tilePos, out Tilestate state);
        return state;
    }
    public float gettilecurrentHP(Vector3Int tilePos)
    {
        if(tilestateinPos.TryGetValue(tilePos, out Tilestate state))
        {
            return state.currentHP;
        }
        var tile = targettile.GetTile(tilePos);
        if(tile != null && tiletypetodata.TryGetValue(tile, out Resourcedata data))
        {
            return data.maxHP;
        }
        return 0;
    }
}
