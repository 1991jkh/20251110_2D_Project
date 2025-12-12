using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Cursor : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] GameObject highlightsprite;

    public Vector3 highlightworldPos { get; private set; }
    public Vector3 mousePos { get; private set; }
    public bool isMouseinboundary { get; private set; }

    private void Update()
    {
        Vector3Int playerCellposition = tilemap.WorldToCell(transform.position);//player world좌표를 tile좌표로

        int minX = playerCellposition.x - 1;
        int maxX = playerCellposition.x + 1;
        int minY = playerCellposition.y - 1;
        int maxY = playerCellposition.y + 2;

        Vector3 mouseworldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseworldPos.z = 0;
        Vector3Int mouseCellposition = tilemap.WorldToCell(mouseworldPos);

        mousePos = tilemap.GetCellCenterWorld(mouseCellposition);


        bool isMousevalid = mouseCellposition.x >= minX && mouseCellposition.x <= maxX &&
                            mouseCellposition.y >= minY && mouseCellposition.y <= maxY;

        isMouseinboundary = isMousevalid;

        Vector3Int clampcellPosition = new Vector3Int//clamp = 특정 값을 최소,최대값 사이로 고정시킴
            (Mathf.Clamp(mouseCellposition.x, minX, maxX), Mathf.Clamp(mouseCellposition.y, minY, maxY), 0);

        highlightsprite.SetActive(true);
        highlightworldPos = tilemap.GetCellCenterWorld(clampcellPosition);
        highlightsprite.transform.position = highlightworldPos;
    }
}
