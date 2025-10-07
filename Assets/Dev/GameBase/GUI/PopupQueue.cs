using Hiker.GUI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PopupTypeName
{
    JoinRushRacing,
    RushRacing,
    DisplayHardMode,
    MoreTime,
}

public class PopupQueue : MonoBehaviour
{
    public static PopupQueue instance = null;
    private List<PopupTypeName> popupQueue;
    private Dictionary<string, string> popupParam;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void AddPopup(PopupTypeName type, string param = null)
    {
        if(popupQueue == null)
        {
            popupQueue = new List<PopupTypeName>();
        }

        if (popupQueue.Contains(type) == false)
        {
            popupQueue.Add(type);
            if(param != null)
            {
                if(popupParam == null)
                {
                    popupParam = new Dictionary<string, string>();
                }
                if (popupParam.ContainsKey(type.ToString()))
                {
                    popupParam[type.ToString()] = param;
                }
                else
                {
                    popupParam.Add(type.ToString(), param);
                }
            }
        }
    }

    public void CheckQueuePopup()
    {
        if (popupQueue == null)
        {
            popupQueue = new List<PopupTypeName>();
        }

        if (popupQueue.Count > 0)
        {
            popupQueue.Sort();
            PopupTypeName first = popupQueue[0];
            popupQueue.RemoveAt(0);

            ShowPopupInQueue(first);
        }
    }
    private void ShowPopupInQueue(PopupTypeName feature)
    {
        switch (feature)
        {
            //case PopupTypeName.JoinRushRacing:
            //    PopupJoinRushRacing.Create();
            //    break;
            //case PopupTypeName.RushRacing:
            //    PopupRushRacing.Create();
            //    break;
            //case PopupTypeName.DisplayHardMode:
            //    int dif = 0;
            //    int.TryParse(popupParam[PopupTypeName.DisplayHardMode.ToString()], out dif);
            //    PopupDisplayHardLevel.Create(dif);
            //    break;
            //case PopupTypeName.MoreTime:
            //    PopupOfferAddTime.Create(popupParam[PopupTypeName.MoreTime.ToString()]);
            //    break;
        }
    }

    public void ClosePopupInQueue(PopupTypeName feature)
    {
        switch (feature)
        {
            case PopupTypeName.JoinRushRacing:
            case PopupTypeName.RushRacing:
            case PopupTypeName.DisplayHardMode:
            case PopupTypeName.MoreTime:
                CheckQueuePopup();
                break;
        }
    }

}
