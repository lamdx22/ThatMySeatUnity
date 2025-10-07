using Hiker.Networks.Data;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using UnityEngine;

public class UIDailyGift : MonoBehaviour
{
    public string CodeName;
    [SerializeField] protected PhanThuongItem uiReward;
    [SerializeField] protected GameObject claimBtn;
    [SerializeField] protected GameObject uiClock;
    private DailyGiftConfig cfg;
    private bool init;
    public void SetData(bool claimed)
    {
        if (init == false)
        {
            init = true;
            cfg = ConfigManager.DailyGiftConfigs[CodeName];
            var r = cfg.Rewards.First();
            uiReward.SetPhanThuong(r.Key, r.Value);
        }
        claimBtn.SetActive(claimed == false);
        uiClock.SetActive(claimed);
    }
    [UIDelegate]
    public virtual void OnClaim()
    {
    }
}
