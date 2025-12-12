using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolmanager : MonoBehaviour
{//instance를 null로 안하고 프로퍼티를 쓰는 이유 : 캡슐화(외부접근차단)
    public static ObjectPoolmanager Instance { get; private set; }

    private Dictionary<GameObject, Queue<GameObject>> pooldic = new();//간소화 가능

    [SerializeField] private GameObject[] prefabTopool;
    [SerializeField] private int poolsize = 10;

    private void Awake()
    {
        if (Instance == null)
        {
            {
                Instance = this;
                Initializepool();
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Initializepool()//pool 초기화
    {
        if (prefabTopool == null || prefabTopool.Length.Equals(0))//prefab이 아예 없어나 있는데 비어있을 때
        {
            return;
        }

        foreach (GameObject prefab in prefabTopool)
        {
            if (prefab == null)//inspector 창에서 연결이 빵꾸났을 때
            {
                continue;
            }
            Queue<GameObject> objectpool = new Queue<GameObject>();

            for (int i = 0; i < poolsize; i++)
            {//transform을 넣는 이유는 필수적이진 않지만 objectpollmanager의 transform을 부모로 지정해 관리가 용이
                GameObject obj = Instantiate(prefab, transform);
                //poolitem.cs에서 return할때 필요
                Poolitem poolitem = obj.AddComponent<Poolitem>();
                poolitem.originalprefab = prefab;

                obj.SetActive(false);
                objectpool.Enqueue(obj);
            }
            pooldic.Add(prefab, objectpool);
        }
    }
    public GameObject Getobject(GameObject prefab)
    {
        if (!pooldic.ContainsKey(prefab))
        {
            Debug.Log("dictionary에 등록안됨");
            return null;
        }

        Queue<GameObject> objectpool = pooldic[prefab];

        if (objectpool.Count.Equals(0))
        {
            Debug.Log("objectpool is empty.make new");
            GameObject newobj = Instantiate(prefab,transform);

            Poolitem poolitem = newobj.GetComponent<Poolitem>();

            if (poolitem.Equals(null))
            {
                poolitem = newobj.AddComponent<Poolitem>();
            }
            poolitem.originalprefab = prefab;

            return newobj;
        }

        GameObject objTospawn = objectpool.Dequeue();
        return objTospawn;
    }

    public void returnTopool(GameObject objectToreturn)
    {
        if (objectToreturn.TryGetComponent<Poolitem>(out Poolitem poolitem))
        {
            GameObject originalprefab = poolitem.originalprefab;

            if (originalprefab != null && pooldic.ContainsKey(originalprefab))
            {
                objectToreturn.SetActive(false);
                objectToreturn.transform.SetParent(Instance.transform);
                //이미 설정되있지만 다시 하는 이유 : 옵젝 풀이 비었을때 새로 만든애들 꼬리표 달기,만일 부모가 바뀌었을때 대비

                pooldic[originalprefab].Enqueue(objectToreturn);
            }
            else
            {
                Destroy(objectToreturn);
            }
        }
        else
        {
            Destroy(objectToreturn);
        }
    }

    public IEnumerator respawnafterdelay(Objectcontrol obj, float delay)
    {
        yield return new WaitForSeconds(60*delay);

        //if(obj.Equals(null))
        //{
        //    yield break;
        //}
        obj.respawn();
    }
}
