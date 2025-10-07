using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class UIClueViews : MonoBehaviour
{
    [SerializeField] private Transform gird;
    [SerializeField] private UIClue cluePrefab;
    [SerializeField] private ScrollRect scrollRect;
    public List<UIClue> uiClues = new List<UIClue>();
    public void SetData(ClueConfig clueConfig)
    {
        uiClues.Clear();
        gird.DestroyChildTranform();
        List<string> clues = clueConfig.Clues;
        for (int i = 0; i < clues.Count; i++)
        {
            UIClue clue = Instantiate(cluePrefab, gird);
            clue.SetData(clues[i]);
            clue.Index = i;
            uiClues.Add(clue);
        }
        ScrollToHead();
    }
    public void ScrollToHead()
    {
        scrollRect.normalizedPosition = new Vector2(0, 1); // Cuộn lên đầu
        //scrollRect.normalizedPosition = new Vector2(0, 0); // Cuộn xuống cuối
    }
    public void SortClues()
    {
        uiClues = uiClues.OrderBy(a => a.SortPoint).ToList();
        for (int i = 0; i < uiClues.Count; i++)
        {
            uiClues[i].transform.SetSiblingIndex(i);
        }
    }
}

