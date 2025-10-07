using Hiker.GUI;
using Hiker.Networks.Data;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UIDailyGiftBonus : MonoBehaviour
{
    public string CodeName;
    public int Index;
    [SerializeField] protected PhanThuongItem uiReward;
    [SerializeField] protected GameObject claimBtn;
    [SerializeField] protected GameObject lockBtn;
    [SerializeField] protected GameObject claimed;
    private DailyGiftConfig cfg;
    private bool init;
    public void SetData(int currentIndex)
    {
        if (init == false)
        {
            init = true;
            cfg = ConfigManager.DailyGiftConfigs[CodeName];
            var r = cfg.Rewards.First();
            uiReward.SetPhanThuong(r.Key, r.Value);
        }
        claimBtn.SetActive(Index == currentIndex);
        lockBtn.SetActive(Index > currentIndex);
        claimed.SetActive(Index < currentIndex);
    }
    [UIDelegate]
    public void OnClaim()
    {
        
    }
    [UIDelegate]
    public void OnLock()
    {
        PopupMessage.Create(MessagePopupType.TEXT, Localization.Get("ClaimPreviousGiftNoti"));
    }
}
