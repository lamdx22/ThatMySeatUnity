using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIBgTextAutoSize : MonoBehaviour
{
    [SerializeField] private RectTransform textRect;
    [SerializeField] private RectTransform rect;
    [SerializeField] private float OffsetSizeH;
    private void Update()
    {
        rect.sizeDelta = new Vector2(rect.sizeDelta.x, textRect.sizeDelta.y + OffsetSizeH);
    }
}
