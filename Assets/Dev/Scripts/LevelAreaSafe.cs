using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UIElements;

public class LevelAreaSafe : MonoBehaviour
{
    private Camera maincamera;
    private Camera uicamera;
    public RectTransform rect1;
    public RectTransform rect2;
    private Vector2 rect1Def = new Vector2(-5.40f, -1.76f);
    private Vector2 rect2Def = new Vector2(5.40f, 9.24f);
    private Vector2 viewSizeDef;
    private float trungDiemDef;
    private bool reposition = false;
    private GameObject checkPoint1;
    private GameObject checkPoint2;
    public static Action GetBoundByZoom;
    public static Action GetBoundBegin;
    private void Awake()
    {
        GetBoundByZoom = SetBoundByZoom;
        GetBoundBegin = SetBoundBegin;
    }
    private void Start()
    {
        maincamera = Camera.main;
        uicamera = UIManager.UIManagerInstance.UICamera;
        viewSizeDef = new Vector2(Mathf.Abs(rect1Def.x - rect2Def.x), Mathf.Abs(rect1Def.y - rect2Def.y));
        trungDiemDef = Mathf.Abs(rect1Def.y + rect2Def.y) * 0.5f;
    }
    private void Update()
    {
        if (reposition) return;
        reposition = true;
        //Debug.Log("position rect1" + rect1.position);
        //Debug.Log("position rect2" + rect2.position);
        Vector2 viewSize = new Vector2(Mathf.Abs(rect1.position.x - rect2.position.x), Mathf.Abs(rect1.position.y - rect2.position.y));
        float trungDiem = Mathf.Abs(rect1.position.y + rect2.position.y) * 0.5f;
        float delta = trungDiem - trungDiemDef;
        Vector2 cur = Vector2.zero;
        cur += Vector2.up * delta;
        LevelControl.LevelControlInstance.transform.position = cur;

        if (viewSize.y < viewSizeDef.y)
        {
            float scale = Mathf.Abs(viewSize.y - viewSizeDef.y);
            float p = scale / viewSizeDef.y;
            LevelControl.LevelControlInstance.transform.localScale = Vector3.one * (1 - p);
        }
        //SetBoundBegin();
    }
    private float Xmin;
    private float Ymin;
    private float Xmax;
    private float Ymax;
    Vector2 bottomLeft;
    Vector2 topRight;
    public void SetBoundByZoom()
    {
        bottomLeft = rect1.position;
        topRight = rect2.position;
        bottomLeft = UIManager.UIManagerInstance.UICamera.WorldToViewportPoint(bottomLeft);
        topRight = UIManager.UIManagerInstance.UICamera.WorldToViewportPoint(topRight);
        //Debug.Log("bottomLeft" + bottomLeft);
        //Debug.Log("topRight" + topRight);
        bottomLeft = Camera.main.ViewportToWorldPoint(bottomLeft);
        topRight = Camera.main.ViewportToWorldPoint(topRight);
        Xmin = bottomLeft.x;
        Ymin = bottomLeft.y;
        Xmax = topRight.x;
        Ymax = topRight.y;
    }
    private void SetBoundBegin()
    {
        SetBoundByZoom();
        if (checkPoint1 == null && checkPoint2 == null)
        {
            checkPoint1 = new GameObject();
            checkPoint2 = new GameObject();
            checkPoint1.name = "CheckPoint_1";
            checkPoint2.name = "CheckPoint_2";
            checkPoint1.transform.parent = LevelControl.LevelControlInstance.transform;
            checkPoint2.transform.parent = LevelControl.LevelControlInstance.transform;
        }
        checkPoint1.transform.position = bottomLeft;
        checkPoint2.transform.position = topRight;
    }
    public bool TrietTieuX(ref Vector3 move)
    {
        if (checkPoint1.transform.position.x >= Xmin && move.x > 0) 
        {
            move.x = 0;
            return true;
        }
        if (checkPoint2.transform.position.x <= Xmax && move.x < 0)
        {
            move.x = 0;
            return true;
        }
        return false;
    }
    public bool TrietTieuY(ref Vector3 move)
    {
        if (checkPoint1.transform.position.y >= Ymin && move.y > 0)
        {
            move.y = 0;
            return true;
        }
        if (checkPoint2.transform.position.y <= Ymax && move.y < 0)
        {
            move.y = 0;
            return true;
        }
        return false;
    }
}
