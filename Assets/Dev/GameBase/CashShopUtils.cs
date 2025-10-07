using System.Collections;
using System.Collections.Generic;
using LitJson;
using System;

using Hiker.Networks.Data;

public partial class CashShopUtils
{
    public static string GetProductPackage(string productId)
    {
        return string.Format("{0}.{1}", ConfigManager.CashShopConfig["PrefixIAP"]["StoreId"], productId);
    }

    public static OfferStoreConfig GetFreeAdsOffer(string name)
    {
        var offersConfigs = ConfigManager.CashShopConfig["FreeAds"];
        if (offersConfigs != null && offersConfigs.ContainsKey(name))
        {
            return offersConfigs[name];
        }
        return null;
    }

    public static OfferStoreConfig GetOfferConfig(string name)
    {
        var offersConfigs = ConfigManager.CashShopConfig["Offers"];

        if (offersConfigs.ContainsKey(name))
        {
            return offersConfigs[name];
        }

        return null;
    }
}