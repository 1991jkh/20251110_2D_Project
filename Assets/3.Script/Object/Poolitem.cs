using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Poolitem : MonoBehaviour
{//왜 objectpoolmanager에서 같이 안하고 따로 빼놨는지는 이해못함
    public GameObject originalprefab;

    public void retureobject()
    {
        if(ObjectPoolmanager.Instance != null)
        {
            ObjectPoolmanager.Instance.returnTopool(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
