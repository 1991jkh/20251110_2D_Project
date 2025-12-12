using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Treecontrol : Objectcontrol
{
    [SerializeField] private GameObject stump;
    [SerializeField] private GameObject tree;

    private bool isStump = false;

    public override void takedamage(float damage)
    {
        currentHP -= damage;
        if(currentHP<40&&!isStump)
        {
            //stump 이미지 교체
            //아이템 드랍
            tree.SetActive(false);
            stump.SetActive(true);
            isStump = true;
            if (data != null && data.dropPrefab != null)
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
        if (currentHP<=0)
        {
            died();
        }
        Debug.Log($"HP : {currentHP}");
    }

    public override void died()
    {
        if(isStump)
        {
            if(data != null && data.dropPrefab != null)
            {
                GameObject droppeditem = ObjectPoolmanager.Instance.Getobject(data.dropPrefab);

                if(droppeditem != null)
                {
                    droppeditem.transform.position = transform.position;
                    droppeditem.SetActive(true);
                }
            }
            if (ObjectPoolmanager.Instance != null)
            {
                ObjectPoolmanager.Instance.StartCoroutine(ObjectPoolmanager.Instance.respawnafterdelay(this, data.respawntime));
            }
            tree.SetActive(true);
            stump.SetActive(false);
            gameObject.SetActive(false);
            isStump = false;
        }
        else
        {
            base.died();
        }
    }

}
