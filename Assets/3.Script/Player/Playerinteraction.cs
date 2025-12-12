using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Playerinteraction : MonoBehaviour
{
    [SerializeField] Tilemap tilemap;
    [SerializeField] Cursor cursor;
    [SerializeField] PlayerStats playerstats;
    [SerializeField] Tilemanager tilemanager;
    [SerializeField] private Vector2 itemPos = new Vector2();
    private Collider2D holditem = null;
    //private Collider2D closeitem = null;

    [SerializeField] private float interactdelay = 1f;
    private float lastinteracttime = 0f;
    [SerializeField] private float pickupdelay = 0.2f;
    private float lastpickuptime = -10f;
    [SerializeField] private Vector2 mouseboxsize = new Vector2(6f, 6f);
    //GameObject gameObject;
    Animator ani;
    Rigidbody2D rb;
    private bool isGround = false;

    [SerializeField] private Storagemanager storageUI;

    [SerializeField] private StructureData structuredata;
    [SerializeField] private GameObject previewobject;
    [SerializeField] private SpriteRenderer previewrenderer;
    [SerializeField] private bool isPlacementValid = false;

    [SerializeField] private LayerMask obstaclelayer;

    private Itemdata holditemdata;
    public int currentholdamount = 0;

    private const string ani_bool_mining = "mining";
    private const string ani_bool_takestuff = "takestuff";
    private const string ani_bool_makestructure = "makestructure";

    private void Awake()
    {
        if (!TryGetComponent<Rigidbody2D>(out rb))
        {
            Debug.Log("Rigidbody2D is null");
        }
        if (!TryGetComponent<Animator>(out ani))
        {
            Debug.Log("Animator is null");
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            isGround = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            isGround = false;
        }
    }
    private void Update()
    {
        Vector3 targetPos = cursor.highlightworldPos;
        Collider2D[] hits = Physics2D.OverlapBoxAll(targetPos, mouseboxsize, 0f);
        Collider2D hititem = null;
        Collider2D hitobject = null;
        Collider2D hittile = null;
        Collider2D hitstructure = null;


        foreach (var hit in hits)
        {
            if (hit == null)
            {
                continue;
            }
            if (hit.CompareTag("Dropitem"))
            {
                hititem = hit;
            }
            else if (hit.TryGetComponent<Objectcontrol>(out _))
            {//out _ -> discard(폐기) -> 성공여부(bool)만 중요하고 반환되는 컴포넌트가 필요 없을 때
             //변수 선언 생략할 때, 값 무시할 때 사용. 지금같은 경우는 component를 갖고있는 hit가 있을 시 그 component는 쓰이지 않으므로 out _
                hitobject = hit;
            }
            else if (hit.CompareTag("Ground"))
            {
                hittile = hit;
            }
            else if (hit.CompareTag("Storage") || hit.CompareTag("Structure"))
            {
                hitstructure = hit;
            }
        }
        if (isGround)
        {
            if (structuredata != null)
            {
                Vector3 cursorPos = cursor.mousePos;
                handlebuildingpreview(cursorPos);
                if (Input.GetMouseButtonDown(0))
                {
                    if (isPlacementValid)
                    {
                        placestructure();
                    }
                    else
                    {
                        Debug.Log("there is no place");
                    }
                    return;
                }
                if (Input.GetMouseButtonDown(1))
                {
                    cancelbuilding();
                    return;
                }
                return;
            }
            if (Input.GetMouseButtonDown(0))
            {
                if (hititem != null && Time.time - lastpickuptime >= pickupdelay)
                {
                    if (cursor.isMouseinboundary)// && closeitem != null)
                    {
                        pickupitem(hititem);
                        lastpickuptime = Time.time;
                        //closeitem = null;
                        return;
                    }
                }
                if (hitstructure != null && holditem != null)
                {
                    if (!holditem.TryGetComponent<Iteminfo>(out Iteminfo iteminfo)) return;
                    Itemdata data = iteminfo.data;

                    if (hitstructure.TryGetComponent<Structureinfo>(out Structureinfo structinfo))
                    {
                        if (!structinfo.isCompleted)
                        {
                            if (structinfo.addneedstuff(data))
                            {
                                ObjectPoolmanager.Instance.returnTopool(holditem.gameObject);
                                holditem = null;
                                ani.SetBool(ani_bool_takestuff, false);
                                Debug.Log("건축재료 투입됨");
                                return;
                            }
                        }
                    }
                    if (hitstructure.TryGetComponent<Storage>(out Storage storage))
                    {
                        if (storage.Additem(data, currentholdamount))
                        {
                            ObjectPoolmanager.Instance.returnTopool(holditem.gameObject);
                            holditem = null;
                            ani.SetBool(ani_bool_takestuff, false);
                            Debug.Log("item add to storage");
                        }
                    }
                    return;
                }
            }

            if (Input.GetMouseButton(0) && holditem == null)
            {
                if (hitobject != null && cursor.isMouseinboundary)
                {
                    rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
                    ani.SetBool(ani_bool_mining, true);

                    if (Time.time - lastinteracttime >= interactdelay)
                    {
                        interact(hitobject);
                        lastinteracttime = Time.time;
                    }
                }
                else if (hittile != null && cursor.isMouseinboundary)
                {
                    rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
                    ani.SetBool(ani_bool_mining, true);
                    if (Time.time - lastinteracttime >= interactdelay)
                    {
                        interact(hittile);
                        lastinteracttime = Time.time;
                    }
                }
                else if (hitstructure != null && cursor.isMouseinboundary)
                {
                    if (hitstructure.TryGetComponent<Structureinfo>(out var structinfo))
                    {
                        if (!structinfo.isCompleted)
                        {
                            rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
                            ani.SetBool(ani_bool_makestructure, true);
                            if (Time.time - lastinteracttime >= interactdelay)
                            {
                                structinfo.buildstructure(playerstats.buildingHPamount);
                                lastinteracttime = Time.time;
                                if (structinfo.isCompleted)
                                {
                                    ani.SetBool(ani_bool_makestructure, false);
                                }
                            }
                        }
                        else
                        {
                            ani.SetBool(ani_bool_makestructure, false);
                        }
                    }
                }
                else
                {
                    ani.SetBool(ani_bool_mining, false);
                    ani.SetBool(ani_bool_makestructure, false);
                    rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                }
            }

            if (Input.GetKeyDown(KeyCode.F) && !storageUI.isOpen)
            {
                if (hitstructure != null && holditem == null && cursor.isMouseinboundary)
                {
                    if (hitstructure.TryGetComponent<Storage>(out Storage storage))
                    {
                        storageUI.open(storage);
                        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
                    }
                }
            }

            if (storageUI.isOpen)
            {
                if (holditem != null)
                {
                    ani.SetBool(ani_bool_takestuff, true);
                }
                if (Input.GetMouseButtonDown(1))
                {
                    storageUI.close();
                    rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                }
                return;
            }

            if (Input.GetMouseButtonUp(0))// || !istargetinmousecell())
            {
                ani.SetBool(ani_bool_mining, false);
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            }

            if (Input.GetKey(KeyCode.F))
            {
                if (holditem != null)
                {
                    dropitem();
                }
            }

            if (holditem != null)
            {
                updateitemPos();
            }
        }
    }

    private void interact(Collider2D target)
    {
        if (target.TryGetComponent<Objectcontrol>(out var obCtrl))
        {
            obCtrl.takedamage(playerstats.gatheringdamage);
            return;
        }

        Vector3 targetPos = cursor.highlightworldPos;
        Vector3Int targetCell = tilemap.WorldToCell(targetPos);//상호작용가능 거리 안의 커서 위치를 셀단위로 변경
        TileBase tileToDig = tilemap.GetTile(targetCell);

        if (tileToDig != null)
        {
            if (tilemanager != null)
            {
                tilemanager.interactwithtile(targetPos, playerstats.gatheringdamage);
            }
            TileBase tiletodigafter = tilemap.GetTile(targetCell);

            if (tiletodigafter == null)
            {
                destroyobjectabovetile(targetPos);
            }
        }
    }
    #region 필요한지 모르겠음 지울예정
    public bool istargetinmousecell()
    {
        Vector3 targetPos = cursor.highlightworldPos;
        Collider2D hit = Physics2D.OverlapBox(targetPos, mouseboxsize, 0f);
        if (hit != null && hit.TryGetComponent<Objectcontrol>(out _))
        {
            return true;
        }

        Vector3Int targetCell = tilemap.WorldToCell(targetPos);
        TileBase tileTodig = tilemap.GetTile(targetCell);

        if (tileTodig != null)
        {
            return true;
        }

        return false;
    }
    #endregion

    public void pickupitem(Collider2D itemcollider)
    {

        Iteminfo info = itemcollider.GetComponent<Iteminfo>();
        if (info == null)
        {
            return;
        }
        Itemdata newitemdata = info.data;

        if (holditem == null)
        {
            holditem = itemcollider;
            holditemdata = newitemdata;
            currentholdamount = 1;
            GameObject item = itemcollider.gameObject;
            item.transform.SetParent(this.transform);//부모를 player로 지정해 위치 고정

            if (item.TryGetComponent<Rigidbody2D>(out Rigidbody2D rbitem))
            {
                rbitem.simulated = false;//rigidbody는 setactive 없음
            }
            if (item.TryGetComponent<BoxCollider2D>(out BoxCollider2D boxcol))
            {
                boxcol.enabled = false;
            }
            //if (item.TryGetComponent<CircleCollider2D>(out CircleCollider2D circol))
            //{
            //    circol.enabled = false;
            //}
            ani.SetBool(ani_bool_takestuff, true);
            updateitemPos();
            Debug.Log("item get");
            return;
        }
        if(holditem != null && holditemdata == newitemdata)
        {
            int maxStack = playerstats.strength;
            if(currentholdamount<maxStack)
            {
                currentholdamount++;
                ObjectPoolmanager.Instance.returnTopool(itemcollider.gameObject);
                Debug.Log($"수량 {currentholdamount} / {maxStack}");
                return;
            }
        }
    }

    private void dropitem()
    {
        if (holditem == null)
        {
            return;
        }
        GameObject item = holditem.gameObject;
        item.transform.SetParent(null);
        if (item.TryGetComponent<Rigidbody2D>(out Rigidbody2D rbitem))
        {
            rbitem.simulated = true;
        }
        if (item.TryGetComponent<BoxCollider2D>(out BoxCollider2D boxcol))
        {
            boxcol.enabled = true;
        }
        //if (item.TryGetComponent<CircleCollider2D>(out CircleCollider2D circol))
        //{
        //    circol.enabled = true;
        //}
        ani.SetBool(ani_bool_takestuff, false);
        holditem = null;
        Debug.Log("item droped");
    }

    private void updateitemPos()
    {
        if (holditem != null)
        {
            holditem.transform.localPosition = itemPos;
        }
    }

    private void handlebuildingpreview(Vector3 targetPos)
    {
        if (previewobject == null || structuredata == null) return;

        float tilesize = 10f;
        float yPosgap = 5f;
        float xPosgap = 0f;
        if (structuredata.size.x % 2 == 0)
        {
            xPosgap = 5f;
        }

        previewobject.transform.position = new Vector3(targetPos.x + xPosgap, targetPos.y - yPosgap, targetPos.z);
        float checkwidth = (structuredata.size.x * tilesize) - 1f;
        float checkheight = (structuredata.size.y * tilesize) - 1f;

        Vector2 checksize = new Vector2(checkwidth, checkheight);

        Vector2 boxcenter = new Vector2(previewobject.transform.position.x, targetPos.y);

        Collider2D[] obstaclehits = Physics2D.OverlapBoxAll(boxcenter, checksize, 0f, obstaclelayer);
        Collider2D[] groundhits = Physics2D.OverlapBoxAll(boxcenter, checksize, 0f, LayerMask.GetMask("ground"));

        bool isObstructed = (obstaclehits.Length > 0);
        bool hasGround = (groundhits.Length > 0);


        if (!isObstructed && hasGround)
        {
            isPlacementValid = true;
            previewrenderer.color = new Color(1, 1, 1, 0.5f);
        }
        else
        {
            isPlacementValid = false;
            previewrenderer.color = new Color(1, 0, 0, 0.5f);
        }
    }

    public void setbuilingmode(StructureData data)
    {
        cancelbuilding();
        structuredata = data;
        previewobject = Instantiate(data.Structureprefab);

        Collider2D col = previewobject.GetComponent<Collider2D>();
        col.enabled = false;

        previewrenderer = previewobject.GetComponent<SpriteRenderer>();
        if (previewrenderer == null)
        {
            previewrenderer = previewobject.GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void cancelbuilding()
    {
        structuredata = null;
        if (previewobject != null) Destroy(previewobject);
    }

    private void placestructure()
    {
        GameObject newbuiling = Instantiate(structuredata.Structureprefab, previewobject.transform.position, Quaternion.identity);
        Structureinfo info = newbuiling.GetComponent<Structureinfo>();

        if (info != null)
        {
            info.isCompleted = false;
            info.currentHP = 0;
        }

        cancelbuilding();
    }

    private void destroyobjectabovetile(Vector3 tileworldPos)
    {
        float tilesize = 10f;
        Vector2 checksize = new Vector2(tilesize * 0.8f, tilesize * 2f);

        Vector3 checkcenter = tileworldPos + new Vector3(0, 5f, 0);

        Collider2D[] hits = Physics2D.OverlapBoxAll(checkcenter, checksize, 0f);

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent<Objectcontrol>(out var obctrl))
            {
                if (!obctrl.isStandingonground())
                {

                    obctrl.died();
                }
            }
        }
    }
}
