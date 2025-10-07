using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopContentSync : NetworkDataSync
{
    public IAPPackageInfo[] items;

    protected override void OnEnable()
    {
        base.OnEnable();
        SyncNetworkData();
    }

    public override void SyncNetworkData()
    {
        if (GameClient.Instance == null) return;
        var uInfo = GameClient.Instance.UInfo;

        foreach (var item in items) 
        {
            item.UpdateInfo();
        }
    }
}
