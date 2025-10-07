using Hiker.GUI;
using Hiker.Networks.Data;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class IAPPackageInfo : MonoBehaviour
{
    public TMP_Text lbPackageName;
    public PhanThuongItem[] items;

    public TMP_Text lbCost;

    [SerializeField] private string PackageName;
    [SerializeField] private bool HideIfPurchased;

    [SerializeField] private string Source = "Shop";

    private void OnEnable()
    {
        if (string.IsNullOrEmpty(PackageName) == false)
        {
            SetInfo(PackageName);
        }
    }

    public void UpdateInfo()
    {
        SetInfo(PackageName);
    }
    public void UpdateInfo_CardPack()
    {
        lbCost.text = UnityIAPManager.instance.GetLocalPrice(PackageName);
    }
    public void SetInfo(string packageName)
    {
        if (PackageName != packageName) PackageName = packageName;

        var cfg = CashShopUtils.GetOfferConfig(packageName);
        if (cfg == null) return;

        //if (cfg.IsNonConsum && HideIfPurchased)
        if (HideIfPurchased)
        {
            var uInfo = GameClient.Instance.UInfo;
            if (uInfo != null)
            {
                var offerData = uInfo.ListOffers.Find(e => e.PackageName == packageName);
                if (offerData != null && offerData.BuyCount > 0)
                {
                    gameObject.SetActive(false);
                    return;
                }
            }
        }

        if (lbPackageName)
        {
            lbPackageName.text = Localization.Get(string.Format("Offer_{0}_name", packageName));
        }

        var rewards = cfg.Content;

        foreach(var item in items)
        {
            if (string.IsNullOrEmpty(item.codeName) == false)
            {
                if (rewards.Keys.Contains(item.codeName))
                {
                    item.SetPhanThuong(item.codeName, rewards[item.codeName]);
                    if(item.gameObject.activeSelf == false) item.gameObject.SetActive(true);
                }
                else if (item.gameObject.activeSelf) item.gameObject.SetActive(false);
            }
            else if(item.gameObject.activeSelf) item.gameObject.SetActive(false);
        }

        if (lbCost) lbCost.text = cfg.Price;

#if IAP_BUILD
        if (UnityIAPManager.instance && UnityIAPManager.instance.IsInitialized())
        {
            if (lbCost) lbCost.text = UnityIAPManager.instance.GetLocalPrice(packageName);

#if UNITY_IOS
            if (lbPackageName)
            {
                var product = UnityIAPManager.instance.GetLocalProduct(packageName);
                if (product != null && product.metadata != null &&
                    string.IsNullOrEmpty(product.metadata.localizedTitle) == false)
                {
                    lbPackageName.text = product.metadata.localizedTitle;
                }
            }
#endif
        }
#endif
    }

    [GUIDelegate]
    public void OnBtnPurchaseClick()
    {
#if UNITY_EDITOR || CHEAT_APK
        GameClient.Instance.srvLayer.RequestPurchaseOffer(PackageName, "fakeTrans100000", "fakeReceipt", "cheat");
#elif IAP_BUILD
        if (UnityIAPManager.instance && UnityIAPManager.instance.IsInitialized())
        {
            GameClient.Instance.srvLayer.RequestUpdateResource(OnCheckSyncDataSuccess, false, true);
        }
        else if (UnityIAPManager.instance)
        {
            UnityIAPManager.instance.ReInitializePurchasing();
        }
#endif
    }

    void OnCheckSyncDataSuccess(bool isSuccess)
    {
        if (isSuccess == false)
        {
            PopupConfirm.Create(Localization.Get("NetworkProblem"), null, false, Localization.Get("ok"), Localization.Get("NoticeTillte"));
            return;
        }
        else
        {
#if IAP_BUILD
            UnityIAPManager.instance.BuyStorePack(PackageName, Source);
#endif
        }
    }
}
