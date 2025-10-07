using Hiker.GUI;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PhanThuongItem : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text lbSoLuong;
    [SerializeField] AvatarItem avatar;

    [Header("Fixed code name")]
    public string codeName;

    static SpriteCollection rewardSprites = null;

    public static SpriteCollection GetRewardCol()
    {
        if (rewardSprites == null)
        {
            rewardSprites = Resources.Load<SpriteCollection>("RewardIcons");
        }

        return rewardSprites;
    }

    public void SetPhanThuong(string codeName, long quantity)
    {
        if (avatar)
            avatar.gameObject.SetActive(false);

        if (icon != null)
        {
            var col = GetRewardCol();
            if (col != null)
            {
                icon.sprite = col.GetSprite(codeName);
            }
        }

        
        if (lbSoLuong != null)
        {
            if (quantity > 0)
            {
                if (codeName == "Gold")
                {
                    lbSoLuong.text = string.Format("{0}", quantity);
                    lbSoLuong.gameObject.SetActive(true);
                }
                else 
                if (codeName.StartsWith("AVA_") || codeName.StartsWith("FR_"))
                {
                    avatar.gameObject.SetActive(true);
                    if (codeName.StartsWith("AVA_"))
                    {
                        avatar.SetAvatarOnly(codeName.Replace("AVA_", string.Empty));
                    }
                    if (codeName.StartsWith("FR_"))
                    {
                        avatar.SetFrameOnly(codeName);
                    }
                    lbSoLuong.gameObject.SetActive(false);
                }
                else
                if (codeName.EndsWith("Time") || codeName.EndsWith("Unlimit") || codeName == "NoAds")
                {
                    lbSoLuong.text = ConfigManager.GetTimeResourceDisplay(quantity);
                    lbSoLuong.gameObject.SetActive(quantity < 99999999);
                }
                else
                {
                    lbSoLuong.text = string.Format("x{0}", quantity);
                    lbSoLuong.gameObject.SetActive(true);
                }
            }
            else
            {
                lbSoLuong.gameObject.SetActive(false);
            }
        }
    }
}
