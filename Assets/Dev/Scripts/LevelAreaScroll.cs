using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class LevelAreaScroll : MonoBehaviour
{
    private Vector2 startTouchPos, endTouchPos;
    private bool isSwiping = false;
    private float destiny;
    [SerializeField] private LevelAreaSafe levelAreaSafe;
    private void Start()
    {
        var uicamera = UIManager.UIManagerInstance.UICamera;
        destiny = Screen.dpi / 160f;
        Input.multiTouchEnabled = false;
    }
    void Update()
    {

        if (Input.GetMouseButtonDown(0) && Utils.IsPointerOverUI() == false) // Bắt đầu vuốt
        {
            startTouchPos = Input.mousePosition;
            endTouchPos = Input.mousePosition;
            isSwiping = true;
        }
        else if (Input.GetMouseButton(0) && isSwiping && Utils.IsPointerOverUI() == false)
        {
            startTouchPos = endTouchPos;
            endTouchPos = Input.mousePosition;
            DetectSwipe();
        }
        else if (Input.GetMouseButtonUp(0) && isSwiping) // Kết thúc vuốt
        {
            /*endTouchPos = Input.mousePosition;
            DetectSwipe();*/
            isSwiping = false;
        }
        

    }   
    
    [SerializeField] private float force;
    public Transform RootLevel
    {
        get
        {
            if (_rootLevel == null)
            {
                _rootLevel = LevelControl.LevelControlInstance.transform.parent;
            }
            return _rootLevel;
        }
    }
    private Transform _rootLevel;
    private void DetectSwipe()
    {
        if (Camera.main.orthographicSize == ScreenPlay.ScreenPlayInstance.ZoomDef)
        {
            return;
        }
        Vector3 swipeVector = endTouchPos - startTouchPos;
        if (Mathf.Abs(swipeVector.y) > Mathf.Abs(swipeVector.x)) // Vuốt dọc
        {
            /*if (swipeVector.y > 50) ;  // Vuốt lên
            else if (swipeVector.y < -50) ; // Vuốt xuống*/
        }
        else // Vuốt ngang
        {
            /*if (swipeVector.x > 50) ; // Vuốt phải
            else if (swipeVector.x < -50) ; // Vuốt trái*/
        }
        Vector3 move = swipeVector.normalized * force * Time.deltaTime * 20 * destiny;
        levelAreaSafe.TrietTieuX(ref move);
        levelAreaSafe.TrietTieuY(ref move);
        RootLevel.position = Vector3.MoveTowards(RootLevel.position, RootLevel.position + move , Time.deltaTime * 40);
    }
}
