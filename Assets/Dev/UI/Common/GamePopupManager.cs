using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GamePopupManager : MonoBehaviour
{
    public static GamePopupManager Instance;
    private static List<GamePopupBase> popups = new List<GamePopupBase>();
    private static Queue<Action> popupSequence = new Queue<Action>();
    public Camera UICamera;
    public int Count
    {
        get
        {
            return popups.Count;
        }
    }
    private void Awake()
    {
        Instance = this;
        this.transform.DestroyChildTranform();
    }
    public static T Create<T>(string codeName) where T : GamePopupBase
    {
        T p = Instantiate(Resources.Load<T>($"UI/Popups/{codeName}"), Instance.transform);
        AddPopup(p);
        return p;
    }
    public static void AddActionQueue(Action action)
    {
        popupSequence.Enqueue(action);
    }
    public static void CallActionQueue()
    {
        if (popupSequence.Count > 0)
        {
            var action = popupSequence.Dequeue();
            action();
        }
    }
    public static void AddPopup(GamePopupBase popup)
    {
        if (!popups.Contains(popup))
        {
            popups.Add(popup);
        }
    }
    public static void RemovePopup(GamePopupBase popup)
    {
        if (popups.Contains(popup))
        {
            popups.Remove(popup);
        }
    }
    public static void CloseAll()
    {
        for (int i = 0; i < popups.Count; i++)
        {
            if (popups[i] != null)
            {
                popups[i].OnClose();
            }
        }
    }

}
