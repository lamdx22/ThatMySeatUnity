using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UICharacterDragger : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IEndDragHandler
{
    enum Touch
    {
        Down,
        Horizontal,
        DragCharacter,
        Up,
    }
    public UnityEvent OnBeginDragEvent;
    public UnityEvent OnDragEvent;
    public UnityEvent OnPointerUpEvent;
    private static float offset = 50; // pixel voi man hinh height - 2160
    private static float px;
    public static bool BlockInteractive;
    private bool isHolding = false;
    private float holdTime = 0f;
    private float holdThreshold = 0.25f; // Thời gian tối thiểu để tính là "hold"
    private void Start()
    {
        px = offset * (Screen.height / 2160f);
    }

    private void Update()
    {
        if (!isHorizontalDrag && !isVerticalDrag && isHolding &&!BlockInteractive)
        {
            holdTime += Time.deltaTime;
            if (holdTime >= holdThreshold)
            {
                Debug.Log("Bấm giữ thành công!");
                if (Mathf.Abs(dragDelta.x) <= dragThreshold && Mathf.Abs(dragDelta.y) <= dragThreshold)
                {
                    isVerticalDrag = true; // Kéo dọc
                    OnBeginDragEvent.Invoke();
                }
            }
        }
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        if (BlockInteractive)
        {
            ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, eventData, ExecuteEvents.cancelHandler);
            return;
        }
        Debug.Log("OnPointerDown");
        isHolding = true;
        holdTime = 0f;
        startDragPosition = eventData.position;
        isHorizontalDrag = false;
        isVerticalDrag = false;
        dragDelta = eventData.position - startDragPosition;
    }
    private bool isHorizontalDrag = false;
    private bool isVerticalDrag = false;
    private Vector2 startDragPosition;
    private float dragThreshold = 10f; // Ngưỡng tối thiểu trước khi xác định hướng
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (BlockInteractive)
        {
            ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, eventData, ExecuteEvents.cancelHandler);
            return;
        }
       /* startDragPosition = eventData.position;
        isHorizontalDrag = false;
        isVerticalDrag = false;*/
        //Phương thức này cho phép bạn chuyển tiếp các sự kiện lên GameObject cha (trong trường hợp này là ScrollView) để chúng vẫn hoạt động bình thường.
        ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, eventData, ExecuteEvents.beginDragHandler);
    }
    private Vector2 dragDelta;
    public void OnDrag(PointerEventData eventData)
    {
        if (BlockInteractive)
        {
            ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, eventData, ExecuteEvents.cancelHandler);
            return;
        }
        //
        dragDelta = eventData.position - startDragPosition;
        Debug.Log("OnDrag");
        // Nếu đã xác định hướng kéo, giữ nguyên trạng thái
        if (!isHorizontalDrag && !isVerticalDrag)
        {
            if (Mathf.Abs(dragDelta.x) > dragThreshold || Mathf.Abs(dragDelta.y) > dragThreshold)
            {
                if (Mathf.Abs(dragDelta.x) > Mathf.Abs(dragDelta.y))
                {
                    isHorizontalDrag = true; // Kéo ngang
                }
                else if (dragDelta.y > dragThreshold)
                {
                    
                    isVerticalDrag = true; // Kéo dọc
                    OnBeginDragEvent.Invoke();
                }
            }
            
        }

        if (isHorizontalDrag)
        {
            //Debug.Log("Kéo ngang ScrollView");
            //Phương thức này cho phép bạn chuyển tiếp các sự kiện lên GameObject cha (trong trường hợp này là ScrollView) để chúng vẫn hoạt động bình thường.
            ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, eventData, ExecuteEvents.dragHandler);
        }
        else if (isVerticalDrag)
        {
            if (OnDragEvent != null)
            {
                //Debug.Log("Kéo dọc - Di chuyển Object");
                OnDragEvent.Invoke();
            }
            ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, eventData, ExecuteEvents.cancelHandler);
        }
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        if (BlockInteractive)
        {
            ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, eventData, ExecuteEvents.cancelHandler);
            return;
        }
        //Phương thức này cho phép bạn chuyển tiếp các sự kiện lên GameObject cha (trong trường hợp này là ScrollView) để chúng vẫn hoạt động bình thường.
        ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, eventData, ExecuteEvents.endDragHandler);
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        if (BlockInteractive)
        {
            ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, eventData, ExecuteEvents.cancelHandler);
            return;
        }
        isHorizontalDrag = false;
        isVerticalDrag = false;
        isHolding = false;
        if (OnPointerUpEvent != null)
        {
            OnPointerUpEvent.Invoke();
        }
    }
}




