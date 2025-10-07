using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterScrollViewVisibleItems : MonoBehaviour
{
    public ScrollRect scrollRect; // Tham chiếu đến ScrollView
    public List<RectTransform> items = new List<RectTransform>(); // Danh sách tất cả item
    private UICharacterViews uiCharacterViews;
    [SerializeField] private GameObject arrowLeft;
    [SerializeField] private GameObject arrowRight;
    private void Start()
    {
        try
        {
            // Đăng ký sự kiện cuộn để kiểm tra khi kéo
            scrollRect.onValueChanged.AddListener(delegate { CheckItemsInvisible(); });
        }
        catch
        {

        }
    }
    public void SetData()
    {
        items.Clear();
        if (uiCharacterViews == null)
        {
            uiCharacterViews = GetComponent<UICharacterViews>();
        }
        foreach (var item in uiCharacterViews.uiCharacters)
        {
            items.Add(item.Value.GetComponent<RectTransform>());
        }
        arrowLeft.SetActive(false);
        arrowRight.SetActive(false);
        Utils.DoAction(this, () =>
        {
            CheckItemsInvisible();
        }, 0.2f);
    }
    private void CheckItemsInvisible()
    {
        //check left
        List<int> inVisibleItems = new List<int>();
        List<int> visibleItems = new List<int>();

        foreach (RectTransform item in items)
        {
            if (IsItemVisible(scrollRect.viewport, item))
            {
                visibleItems.Add(item.transform.GetSiblingIndex());
            }
            else
            {
                inVisibleItems.Add(item.transform.GetSiblingIndex());
            }
        }
        visibleItems = visibleItems.OrderBy(x => x).ToList();
        int count = visibleItems.Count;
        bool showLeft = false;
        bool showRight = false;
        if (visibleItems.Count > 0)
        {
            for (int i = 0; i < inVisibleItems.Count; i++)
            {
                if (inVisibleItems[i] < visibleItems[0])
                {
                    showLeft = true;
                }
                if (inVisibleItems[i] > visibleItems[count - 1])
                {
                    showRight = true;
                }
            }
        }
        arrowLeft.SetActive(showLeft);
        arrowRight.SetActive(showRight);
    }
    public List<int> GetVisibleItems()
    {
        RectTransform viewport = scrollRect.viewport;
        List<int> visibleItems = new List<int>();

        foreach (RectTransform item in items)
        {
            if (IsItemVisible(viewport, item))
            {
                visibleItems.Add(item.transform.GetSiblingIndex());
            }
        }
        //Debug.Log("Items đang hiển thị: " + visibleItems.Count);
        return visibleItems;
    }
    bool IsItemVisible(RectTransform viewport, RectTransform item)
    {
        if (viewport != null && item != null)
        {
            Vector3[] itemCorners = new Vector3[4];
            item.GetWorldCorners(itemCorners);

            Vector3[] viewportCorners = new Vector3[4];
            viewport.GetWorldCorners(viewportCorners);

            /*return itemCorners[0].y >= viewportCorners[0].y &&  // Item top trên Viewport top
                   itemCorners[2].y <= viewportCorners[2].y;   // Item bottom dưới Viewport bottom*/
            return itemCorners[0].x >= viewportCorners[0].x &&  // Item left >= Viewport left
               itemCorners[3].x <= viewportCorners[3].x;    // Item right <= Viewport right
        }
        return false;
    }
}
