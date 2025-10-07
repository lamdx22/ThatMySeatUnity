using Hiker.GUI;
using Hiker.Networks.Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChooseAvaItem : MonoBehaviour
{
    [HideInInspector] public string type;
    public AvatarItem avatarItem;
    public GameObject choosingImg;
    public GameObject lockImg;

    string itemName;
    bool isLock = false;
    public void SetInfo(string ava, string frame, bool beLocked)
    {
        if (type == "Avatar") 
        {
            itemName = ava;
            frame = "FR_blue";
        }
        if (type == "Frame") 
        {
            itemName = frame;
            ava = string.Empty;
        } 
        avatarItem.SetInfo(ava, frame);
        isLock = beLocked;
        UpdateState();
    }

    public void UpdateState()
    {
        bool isChoosing = false;
        var display = GameClient.Instance.UInfo.Display;
        
        if(type == "Avatar")
        {
            if (display != null) isChoosing = itemName == display.Ava;
        }
        if (type == "Frame")
        {
            if (display != null) isChoosing = itemName == display.Fra;
        }

        choosingImg.gameObject.SetActive(isLock == false && isChoosing);
        lockImg.gameObject.SetActive(isLock);
    }

    [GUIDelegate]
    public void OnItemPress()
    {
        
    }
}
