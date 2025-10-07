using Hiker.GUI;
using Hiker.Networks.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class AvatarItem : MonoBehaviour
{
    [SerializeField] Image imgAvatar;
    [SerializeField] Image imgFrame;
    [SerializeField] Image imgMask;
    [SerializeField] Sprite defaultAva;

    //[SerializeField] SpriteCollection avatarCol;
    [SerializeField] SpriteCollection frameCol;
    [SerializeField] SpriteCollection maskCol;

    public void SetAva(string ava)
    {
        
    }

    public void SetAvatarOnly(string ava)
    {
        if (imgFrame != null) imgFrame.gameObject.SetActive(false);
        if (imgMask != null) 
        {
            imgMask.GetComponent<Mask>().enabled = false;
            imgMask.GetComponent<Image>().enabled = false;
        }
        SetAva(ava);
    }

    public void SetFrameOnly(string frame)
    {
        if (imgAvatar != null) imgAvatar.gameObject.SetActive(false);
        SetFrame(frame);
    }

    public void SetFrame(string frame)
    {
        var spFrame = frameCol.GetSprite(frame);
        if (spFrame == null)
        {
            spFrame = frameCol.GetSprite("FR_blue");
        }
        if (imgFrame != null) imgFrame.sprite = spFrame;

        var mask = frame.Replace("FR_", "Mask_");
        var spMask = maskCol.GetSprite(mask);
        if (spMask == null)
        {
            spMask = maskCol.GetSprite("Mask_Base");
        }
        if (imgMask != null) imgMask.sprite = spMask;
    }

    public void SetInfo(string ava, string frame)
    {
        SetAva(ava);
        SetFrame(frame);
        
        //if (string.IsNullOrEmpty(frame)) frame = "FR1";
        //if (imgFrame != null && imgFrame.name != frame)
        //{
        //    Destroy(imgFrame.gameObject);
        //    imgFrame = null;
        //}

        //if (imgFrame == null)
        //{
        //    imgFrame = Instantiate(Resources.Load<GameObject>("UI/Frames/" + frame), transform);
        //    imgFrame.transform.SetSiblingIndex(1);
        //    imgFrame.name = frame;
        //}
    }

    //public string GetHashAvaByName(string userName)
    //{
    //    if (avatarCol == null || avatarCol.sprites == null ||
    //        avatarCol.sprites.Length == 0)
    //        return string.Empty;

    //    if (ConfigManager.avaConfig == null || ConfigManager.avaConfig.Norm == null || ConfigManager.avaConfig.Norm.Length == 0)
    //    {
    //        return string.Empty;
    //    }

    //    var sp = avatarCol.sprites[Mathf.Abs(userName.GetHashCode()) % ConfigManager.avaConfig.Norm.Length];
    //    if (sp == null) return string.Empty;

    //    return sp.name;
    //}
    //public string GetHashFrameByName(string userName)
    //{
    //    //if (frameCol == null || frameCol.sprites == null ||
    //    //    frameCol.sprites.Length == 0)
    //    //    return string.Empty;
    //    if (ConfigManager.avaConfig == null || ConfigManager.avaConfig.NormFrames == null || ConfigManager.avaConfig.NormFrames.Length == 0)
    //    {
    //        return string.Empty;
    //    }

    //    var sp = ConfigManager.avaConfig.NormFrames[Mathf.Abs(userName.GetHashCode()) % ConfigManager.avaConfig.NormFrames.Length];
    //    if (sp == null) return string.Empty;

    //    return sp;
    //}
}
