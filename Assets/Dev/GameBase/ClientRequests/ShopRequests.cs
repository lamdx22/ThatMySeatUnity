using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Hiker.Networks
{
#if SOCIAL_LOGIN && UNITY_ANDROID
    using GooglePlayGames;
#endif

    using Hiker.GUI;
    using Hiker.Networks.Data;
    using LitJson;
    using System;
    using System.Transactions;
    public partial class ServerLayer : MonoBehaviour
    {
        void ProcessCheatPurchaseReq(PurchaseRequestBase request)
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            // cheat as windows platform if run game from Unity Editor
            request.platform = "windows";
            request.receipt = "asvrtr4654hfghfgh";
#elif UNITY_ANDROID && CHEAT_APK
            // cheat as windows platform if run game from Unity Editor
            request.platform = "android";
            request.receipt = "asvrtr4654hfghfgh";
#endif
        }
        public void RequestPurchaseOffer(string productId, string transactionID, string receipt, string where)
        {
            RequestUpdateResource((re) =>
            {
                var req = new PurchaseRequestBase();
                req.packageName = productId;
                req.transID = transactionID;
                req.receipt = receipt;

                req.UpdateGIDData();
                if (string.IsNullOrEmpty(req.token))
                {
                    req.token = GameClient.Instance.UInfo.Gamer.Token;
                }
                ProcessCheatPurchaseReq(req);

                this.client.SendRequest("RequestBuyOffer", LitJson.JsonMapper.ToJson(req),
                (data) =>
                {
                    var response = JsonMapper.ToObject<PurchaseResponse>(data);
                    if (response.ErrorCode == ERROR_CODE.OK)
                    {
#if IAP_BUILD
                        if (UnityIAPManager.instance != null && string.IsNullOrEmpty(response.transID) == false)
                        {
                            UnityIAPManager.instance.ConfirmPendingPurchase(response.transID, response.isRestorePurchase == false);
                        }
#endif
                        OnPurchaseSuccess(response, where);

                        GameClient.Instance.UpdateUserInfo(response.UInfo, true);

                        //if (PopupBattlePass.instance)
                        //{
                        //    PopupBattlePass.instance.RequestGetBattlePassData();
                        //}
                        //if (PopupVipBundle.instance)
                        //{
                        //    PopupVipBundle.instance.ShowAnimPurchased();
                        //}

                        //if (PopupPurchasePowerUp.instance)
                        //{
                        //    PopupPurchasePowerUp.instance.OnCloseBtnClick();
                        //}

                        //if (PopupBeginnerBundle.instance)
                        //{
                        //    PopupBeginnerBundle.instance.OnCloseBtnClick();
                        //}

                        //if (PopupNoAds24h.instance && productId.StartsWith("NoAds24"))
                        //{
                        //    PopupNoAds24h.instance.OnCloseBtnClick();
                        //}

                        //if (PopupNoAds.instance && productId.StartsWith("NoAdsBundle"))
                        //{
                        //    PopupNoAds.instance.OnCloseBtnClick();
                        //}

                        //if (productId.StartsWith("GoldPack") && PopupPurchaseGold.instance)
                        //{
                        //    PopupPurchaseGold.instance.OnCloseBtnClick();
                        //}

                        //if (PopupHetTheLuc.instance)
                        //{
                        //    var mat = GameClient.instance.UInfo.GetCurrentMaterial(ConfigManager.TheLucUnlimit);

                        //    if (mat != null && mat.Num > 0)
                        //    {
                        //        PopupHetTheLuc.instance.OnCloseBtnClick();
                        //    }
                        //}
                    }
                    else if (response.ErrorCode == ERROR_CODE.IAP_TRANSACTION_EXISTED)
                    {
#if IAP_BUILD
                        if (UnityIAPManager.instance != null && string.IsNullOrEmpty(response.transID) == false)
                        {
                            UnityIAPManager.instance.ConfirmPendingPurchase(response.transID, response.isRestorePurchase == false);
                        }
#endif
                    }
                    else if (response.ErrorCode == ERROR_CODE.IAP_PACKAGE_NOT_TRUE)
                    {
                        Debug.Log("IAP_PACKAGE_NOT_TRUE");
#if IAP_BUILD
                        if (UnityIAPManager.instance != null && string.IsNullOrEmpty(response.transID) == false)
                        {
                            UnityIAPManager.instance.RemoveProcessingProduct(response.transID);
                        }
#endif
                    }
                    else
                    {
                        OnPurchaseFail(response);
                    }
                },
                showLoading: true,
                ignoreError: false,
                (isNetworkErr, err) =>
                {
                });
            }, true, true);
            
        }
        private void OnPurchaseSuccess(PurchaseResponse response, string where)
        {
#if IAP_BUILD
            if (response.isTest == false)
            {
                if (UnityIAPManager.instance && UnityIAPManager.instance.cacheSuccessProduct != null)
                {
                    //if (AppFlyerManager.Instance)
                    //{
                    //    AppFlyerManager.Instance.AppsFlyerPurchaseEvent(UnityIAPManager.instance.cacheSuccessProduct);
                    //}

                    //if (FalconSDKInit.instance)
                    //{
                    //    int maxPassedLevel = UInfo.GetHighestClearChapter();
                    //    FalconSDKInit.instance.InappLog(UnityIAPManager.instance.cacheSuccessProduct,
                    //        maxPassedLevel, where);

                    //    FalconSDKInit.instance.FunnelLog(maxPassedLevel, FalconSDKInit.IAPPurchaseFunnel, "purchase_" + UInfo.gamer.PurchaseCount, UInfo.gamer.PurchaseCount - 1);
                    //}

                    var p = UnityIAPManager.instance.cacheSuccessProduct;

                    string type = "Offer";

                    var revenue = p.metadata.localizedPrice;
                    var netRateRevenue = 0.63m;
                    revenue *= netRateRevenue;

                    AnalyticsManager.LogPurchase(type,
                        p.definition.id,
                        revenue.ToString(System.Globalization.CultureInfo.InvariantCulture),
                        p.metadata.isoCurrencyCode);

#if FALCON_ANALYTIC
                    if (FalconSDKHikerInit.instance && where != "cheat")
                    {
                        FalconSDKHikerInit.InappLog(p.definition.id, p.metadata.isoCurrencyCode, p.metadata.localizedPrice, p.transactionID, string.Empty,
                            GameClient.instance.UInfo.GetCurrentPassedLevel(), string.IsNullOrEmpty(where) ? "Shop" : where);
                    }
#endif
                }
            }
#endif
        }

        public bool OnPurchaseFail(PurchaseResponse response)
        {
            ProcessErrorResponse(response);
            return false;
        }


        public void RequestLogUnityIAP(string productId, string transactionID, string where)
        {
            var req = new UnityIAPLogRequest();
            req.productID = productId;
            req.transID = transactionID;
            req.success = true;

            req.UpdateGIDData();
            if (string.IsNullOrEmpty(req.token))
            {
                req.token = GameClient.Instance.UInfo.Gamer.Token;
            }

            this.client.SendRequest("LogUnityIAPPurchaseRequest", LitJson.JsonMapper.ToJson(req),
                (data) =>
                {
                    var response = JsonMapper.ToObject<PurchaseWithAFResponse>(data);
                    if (response.ErrorCode == ERROR_CODE.OK)
                    {
                        if (response.rewardThisTime == true)
                        {
                            OnAFValidateSuccess(response, where);
                        }
                    }
                    else if (response.ErrorCode == ERROR_CODE.IAP_TRANSACTION_EXISTED)
                    {
#if IAP_BUILD
                        if (UnityIAPManager.instance != null && string.IsNullOrEmpty(response.transID) == false)
                        {
                            UnityIAPManager.instance.ConfirmPendingPurchase(response.transID);
                        }
#endif
                    }
                    else if (response.ErrorCode == ERROR_CODE.IAP_PACKAGE_NOT_TRUE)
                    {
#if IAP_BUILD
                        if (UnityIAPManager.instance != null && string.IsNullOrEmpty(response.transID) == false)
                        {
                            UnityIAPManager.instance.RemoveProcessingProduct(response.transID);
                        }
#endif
                    }
                    else
                    {
                        OnAFValidateFail(response);
                    }
                },
                showLoading: true,
                ignoreError: false,
                (isNetworkErr, err) =>
                {
                });
        }

        public void RequestLogAppsflyerValidate(string orderId, string transactionID)
        {
            var req = new AppsflyerValidateLogRequest();
            req.transID = transactionID;
            req.orderID = orderId;
            req.success = true;

            req.UpdateGIDData();
            if (string.IsNullOrEmpty(req.token))
            {
                req.token = GameClient.Instance.UInfo.Gamer.Token;
            }

            this.client.SendRequest("LogAppsflyerValidatePurchaseRequest", LitJson.JsonMapper.ToJson(req),
                (data) =>
                {
                    var response = JsonMapper.ToObject<PurchaseWithAFResponse>(data);
                    if (response.ErrorCode == ERROR_CODE.OK)
                    {
                        if (response.rewardThisTime == true)
                        {
                            string where = "";
#if IAP_BUILD
                            if (UnityIAPManager.instance != null)
                            {
                                where = UnityIAPManager.sourceRequest;
                            }
#endif
                            OnAFValidateSuccess(response, where);
                        }
                    }
                    else if (response.ErrorCode == ERROR_CODE.IAP_TRANSACTION_EXISTED)
                    {
#if IAP_BUILD
                        if (UnityIAPManager.instance != null && string.IsNullOrEmpty(response.transID) == false)
                        {
                            UnityIAPManager.instance.ConfirmPendingPurchase(response.transID);
                        }
#endif
                    }
                    else if (response.ErrorCode == ERROR_CODE.IAP_PACKAGE_NOT_TRUE)
                    {
#if IAP_BUILD
                        if (UnityIAPManager.instance != null && string.IsNullOrEmpty(response.transID) == false)
                        {
                            UnityIAPManager.instance.RemoveProcessingProduct(response.transID);
                        }
#endif
                    }
                    else
                    {
                        OnAFValidateFail(response);
                    }
                },
                showLoading: true,
                ignoreError: false,
                (isNetworkErr, err) =>
                {
                });

        }

        public void OnAFValidateSuccess(PurchaseWithAFResponse response, string where)
        {
            ReloadWhenSuccess(response.UInfo);
#if IAP_BUILD
            if (UnityIAPManager.instance != null && string.IsNullOrEmpty(response.transID) == false)
            {
                UnityIAPManager.instance.ConfirmPendingPurchase(response.transID, true);
            }
#endif
#if IAP_BUILD
            if (UnityIAPManager.instance != null)
            {
                var p = UnityIAPManager.instance.GetLocalProduct(response.productID);

                string type = "Offer";

                var revenue = p.metadata.localizedPrice;
                var netRateRevenue = 0.63m;
                revenue *= netRateRevenue;

                AnalyticsManager.LogPurchase(type,
                    response.productID,
                    revenue.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    p.metadata.isoCurrencyCode);
#if FALCON_ANALYTIC
                if (FalconSDKHikerInit.instance && where != "cheat")
                {
                    FalconSDKHikerInit.InappLog(response.productID, p.metadata.isoCurrencyCode,
                        p.metadata.localizedPrice,
                        response.transID, string.Empty,
                        GameClient.instance.UInfo.GetCurrentPassedLevel(),
                        string.IsNullOrEmpty(where) ? "Shop" : where);
                }
#endif
            }
#endif
        }

        public void OnAFValidateFail(PurchaseWithAFResponse response)
        {
            ProcessErrorResponse(response);
        }
        public void ReloadWhenSuccess(UserInfo uInfo)
        {
            GameClient.Instance.UpdateUserInfo(uInfo, true);

            GameClient.Instance.SaveUserInfo();
            
            //if (PopupNoAds.instance)
            //{
            //    PopupNoAds.instance.OnCloseBtnClick();
            //}
        }
    }
}