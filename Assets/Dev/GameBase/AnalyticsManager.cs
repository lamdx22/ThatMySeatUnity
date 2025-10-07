using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

#if FIRE_BASE
using Firebase.Extensions;
using AppsFlyerSDK;

#endif

#if FALCON_ANALYTIC
using Falcon.FalconAnalytics.Scripts.Enum;
#endif

#if ANALYTICS_UNITY
using UnityEngine.Analytics;
#endif

#if USE_APPSFLYER
using AppsFlyerSDK;
#endif


public class AnalyticsManager : MonoBehaviour
{
    public static bool FirebaseCheckDependenciesSuccess { get; set; }

    private static bool IsInited = false;

    void Start()
    {
#if FIRE_BASE
        // Initialize Firebase
        if (FirebaseCheckDependenciesSuccess == false)
        {
            Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task => {
                var dependencyStatus = task.Result;
                if (dependencyStatus == Firebase.DependencyStatus.Available)
                {
                    // Create and hold a reference to your FirebaseApp,
                    // where app is a Firebase.FirebaseApp property of your application class.
                    // Crashlytics will use the DefaultInstance, as well;
                    // this ensures that Crashlytics is initialized.
                    Firebase.FirebaseApp app = Firebase.FirebaseApp.DefaultInstance;
                    FirebaseCheckDependenciesSuccess = true;
                    // Set a flag here for indicating that your project is ready to use Firebase.
                }
                else
                {
                    UnityEngine.Debug.LogError(System.String.Format(
                      "Could not resolve all Firebase dependencies: {0}", dependencyStatus));
                    // Firebase Unity SDK is not safe to use here.
                }
            });
        }
#endif
    }

    public static void SetUserProperty(string propName, string value)
    {
#if FIRE_BASE
        if (FirebaseCheckDependenciesSuccess)
            Firebase.Analytics.FirebaseAnalytics.SetUserProperty(propName, value);
#endif
    }

    public static void SetCustomUserId(string userId)
    {
#if USE_APPSFLYER
        AppsFlyer.setCustomerUserId(userId);
#endif

#if FIRE_BASE
        if (FirebaseCheckDependenciesSuccess)
        {
            Firebase.Analytics.FirebaseAnalytics.SetUserId(userId);
            //Firebase.Analytics.FirebaseAnalytics.SetSessionTimeoutDuration(new TimeSpan(0, 10, 0));
            //if (GameClient.instance.UInfo.Gamer.RegisterTime != null)
            //{
            //    var register_time = GameClient.instance.UInfo.Gamer.RegisterTime;
            //    Firebase.Analytics.FirebaseAnalytics.SetUserProperty("DateOfBirth", register_time.ToString("yyyyMMdd"));
            //}
        }
#endif
    }

    public static void LogEvent(string event_name, params AnalyticsParameter[] parameters)
    {
        Hiker.HikerLog.LogEditorOnly("ANALYTICS - " + event_name + ": " + LitJson.JsonMapper.ToJson(parameters));
#if UNITY_EDITOR || CHEAT_APK
        //var ev1 = event_name.ToLowerInvariant();
        //if (ev1.StartsWith("complete_level_") && int.TryParse(ev1.Substring(15), out int level) && (level % 5 == 0 || level < 5))
        //{
        //    Debug.Log(event_name);
        //}
        return;
#endif
        // TODO: Set custom user id
        //GameClient.instance.UInfo.GID.ToString()

        //#if UNITY_ANDROID || UNITY_IOS

        //        if (!IsInited && GameClient.instance != null && GameClient.instance.UInfo != null && GameClient.instance.UInfo.Gamer != null)
        //        {
        //            IsInited = true;

        //            var userId = GameClient.instance.UInfo.GID.ToString();
        //            SetCustomUserId()
        //        }
        //#endif

        //#if ANALYTICS_UNITY || FACEBOOK_ANALYTICS
        //        var event_parameters = new Dictionary<string, object>();

        //        for (int i = 0; i < parameters.Length; i++)
        //        {
        //            var parameter_name = parameters[i].Name;
        //            var parameter_value = parameters[i].Value;
        //            event_parameters[parameter_name] = parameter_value;
        //        }

        //#if ANALYTICS_UNITY
        //        UnityEngine.Analytics.Analytics.CustomEvent(event_name, event_parameters);
        //#endif

        //#if FACEBOOK_ANALYTICS
        //        // turn off fb log event to use events from Appsflyer
        //        //Facebook.Unity.FB.LogAppEvent(event_name, null, event_parameters);
        //#endif

        //#endif

#if FIRE_BASE
        if (FirebaseCheckDependenciesSuccess)
        {
            var firebase_parameters = Hiker.Util.ListPool<Firebase.Analytics.Parameter>.Claim();

            for (int i = 0; i < parameters.Length; i++)
            {
                var parameter_name = parameters[i].Name;
                var parameter_value = parameters[i].Value;
                Firebase.Analytics.Parameter firebase_parameter = null;

                if (parameter_value is double || parameter_value is float)
                {
                    firebase_parameter = new Firebase.Analytics.Parameter(parameter_name, Convert.ToDouble(parameter_value));
                }
                else if (parameter_value is int || parameter_value is long)
                {
                    firebase_parameter = new Firebase.Analytics.Parameter(parameter_name, Convert.ToInt64(parameter_value));
                }
                else if (parameter_value is null)
                {
                    firebase_parameter = new Firebase.Analytics.Parameter(parameter_name, "");
                }
                else
                {
                    firebase_parameter = new Firebase.Analytics.Parameter(parameter_name, parameter_value.ToString());
                }

                if (firebase_parameter != null)
                {
                    firebase_parameters.Add(firebase_parameter);
                }
            }

            Firebase.Analytics.FirebaseAnalytics.LogEvent(event_name, firebase_parameters.ToArray());
            Hiker.Util.ListPool<Firebase.Analytics.Parameter>.Release(firebase_parameters);
        }
#endif

        //[ 01/26/2018 10:15:16 AM: PhuongND] - APPFLYER
#if USE_APPSFLYER
        var ev = event_name.ToLowerInvariant();
        if (System.Array.IndexOf(AppsflyerEvents, ev) > -1)
        {
            Dictionary<string, string> appflyerParameters = new Dictionary<string, string>();
            for (int i = 0; i < parameters.Length; i++)
            {
                if (parameters[i].Value is null)
                {
                    continue;
                }
                appflyerParameters.Add(parameters[i].Name, parameters[i].Value.ToString());
            }
            AppsFlyer.sendEvent(event_name, appflyerParameters);
        }
#endif
    }

    static readonly string[] AppsflyerEvents = new string[]
    {
        "af_purchase",
        "af_ad_revenue",
        "ads_reward_complete",
        "ads_reward_show_success",
        "ads_reward_click",
        "ads_inter_click",
        "ads_inter_show",
        "af_level_achieved",
    };

    public static void LogAFConversionDataSuccess(Dictionary<string, object> values)
    {
        List<AnalyticsParameter> parameters = Hiker.Util.ListPool<AnalyticsParameter>.Claim();
        if (values != null)
        {
            foreach (var item in values)
            {
                parameters.Add(new AnalyticsParameter(item.Key, item.Value));
            }
        }
        LogEvent("af_ConversionDataSuccess", parameters.ToArray());
        Hiker.Util.ListPool<AnalyticsParameter>.Release(parameters);
    }

    public static void LogEarnVirtualCurrency(string resName, long value)
    {
#if FIRE_BASE
        LogEvent("earn_virtual_currency", new AnalyticsParameter("virtual_currency_name", resName), new AnalyticsParameter("value", value));
#endif
    }

    public static void LogSpendVirtualCurrency(string itemName, string resName, long value)
    {
#if FIRE_BASE
        LogEvent("spend_virtual_currency", new AnalyticsParameter("item_name", itemName),
            new AnalyticsParameter("virtual_currency_name", resName), new AnalyticsParameter("value", value));
#endif
    }

    public static void LogPurchase(string type, string product_id, string price, string currencyCode)
    {
#if FACEBOOK_ANALYTICS
//#if UNITY_ANDROID || UNITY_IOS
//        var parameters = new Dictionary<string, object>();
//        parameters[Facebook.Unity.AppEventParameterName.ContentID] = product_id;
//        parameters[Facebook.Unity.AppEventParameterName.NumItems] = 1;
//        parameters[Facebook.Unity.AppEventParameterName.ContentType] = type;
//        parameters[Facebook.Unity.AppEventParameterName.Currency] = currencyCode;
//        Facebook.Unity.FB.LogPurchase(price, "USD", parameters);
//#endif
#endif
#if USE_APPSFLYER && (UNITY_ANDROID || UNITY_IOS)
        AppsFlyer.sendEvent(AFInAppEvents.PURCHASE, new Dictionary<string, string>()
        {
            { AFInAppEvents.CONTENT_ID, product_id },
            { AFInAppEvents.QUANTITY, "1" },
            { AFInAppEvents.REVENUE,  price },
            { AFInAppEvents.CONTENT_TYPE, type },
            { AFInAppEvents.CURRENCY, currencyCode }
        });
#endif
    }

    public static void LogAdRevenue(string adPlatform,
        string adNetwork, string adFormat, string adUnit,
        double rev, string currencyCode = "USD",
        int adType = 0, string adPrecision = "", string adWhere = "", string adCountry = "")
    {
#if FIRE_BASE
        Firebase.Analytics.Parameter[] AdParameters = {
            new Firebase.Analytics.Parameter("ad_platform", adPlatform),
            new Firebase.Analytics.Parameter("ad_source", adNetwork),
            new Firebase.Analytics.Parameter("ad_unit_name", adUnit),
            new Firebase.Analytics.Parameter("ad_format", adFormat),
            new Firebase.Analytics.Parameter("currency", currencyCode),
            new Firebase.Analytics.Parameter("value", rev)
        };
        Firebase.Analytics.FirebaseAnalytics.LogEvent("ad_impression", AdParameters);
#endif

#if USE_APPSFLYER && (UNITY_ANDROID || UNITY_IOS)
        var dic = new Dictionary<string, string>
        {
            { AdRevenueScheme.AD_TYPE, ((AdType)adType).ToString() },
            { AdRevenueScheme.AD_UNIT, adUnit },
            { AdRevenueScheme.COUNTRY, adCountry },
            { AdRevenueScheme.PLACEMENT, adWhere },
        };
        var mediateNetworkType = MediationNetwork.IronSource;
        if (adPlatform == "AdMob")
        {
            mediateNetworkType = MediationNetwork.GoogleAdMob;
        }
        else if (adPlatform == "AppLovin")
        {
            mediateNetworkType = MediationNetwork.ApplovinMax;
        }

        var logAdRev = new AFAdRevenueData(adNetwork, mediateNetworkType, currencyCode, rev);
        AppsFlyer.logAdRevenue(logAdRev, dic);
#endif

#if FALCON_ANALYTIC
        int highestChapter = GameClient.instance.UInfo.GetCurrentPassedLevel();
        if (FalconSDKHikerInit.instance)
        {
            FalconSDKHikerInit.AdsLog(
                (AdType)adType,
                adWhere,
                adPrecision,
                adCountry,
                rev,
                adNetwork,
                adPlatform,
                highestChapter,
                null);
        }
#endif
    }

    // ======================= ADS =====================================================
    // ------ Ads Reward --------------
    public static void LogEventAdRewardClick(string placement)
    {
        LogEvent("ads_reward_click", new AnalyticsParameter("placement", placement));
    }
    public static void LogEventAdRewardLoaded(string placement)
    {
        LogEvent("ads_reward_load", new AnalyticsParameter("placement", placement));
    }
    public static void LogEventAdRewardShowSuccess(string placement)
    {
        LogEvent("ads_reward_show_success", new AnalyticsParameter("placement", placement));
    }
    public static void LogEventAdRewardShowFailed(string placement)
    {
        LogEvent("ads_reward_show_fail", new AnalyticsParameter("placement", placement));
    }
    /// <summary>
    /// Goi khi nhan thuong thanh cong
    /// </summary>
    /// <param name="placement"></param>
    public static void LogEventAdRewardCompleted(string placement)
    {
        LogEvent("ads_reward_complete", new AnalyticsParameter("placement", placement));
    }
    // ------ Ads Inter --------------
    public static void LogEventAdInterClick()
    {
        LogEvent("ads_inter_click");
    }
    public static void LogEventAdInterLoadSuccess()
    {
        LogEvent("ads_inter_load_success");
    }
    public static void LogEventAdInterLoadFailed(string errorMsg)
    {
        LogEvent("ads_inter_load_fail", new AnalyticsParameter("errormsg", errorMsg));
    }
    public static void LogEventAdInterShowSuccess()
    {
        LogEvent("ads_inter_show");
    }
    // ================================================================================
    // ================================= LEVELS =======================================

    public static void LogTutStart(int step, string description)
    {
        LogEvent("tut_start_step",
                new AnalyticsParameter("step", step),
                new AnalyticsParameter("description", description));
//#if USE_APPSFLYER
//        Dictionary<string, string> appflyerParameters = new Dictionary<string, string>();
//#endif
    }

    public static void LogTutEnd(int step, string description)
    {
        LogEvent("tut_end_step",
                new AnalyticsParameter("step", step),
                new AnalyticsParameter("description", description));
#if USE_APPSFLYER
        Dictionary<string, string> appflyerParameters = new Dictionary<string, string>();
        appflyerParameters.Add("af_success", "true");
        appflyerParameters.Add("af_tutorial_id", step.ToString());
        AppsFlyer.sendEvent("af_tutorial_completion", appflyerParameters);
#endif

#if FALCON_ANALYTIC
#if CHEAT_APK || UNITY_EDITOR
#else
        string keyTut = "tut_step_" + step;
        if (PlayerPrefs.GetInt(keyTut, 0) == 0)
        {
            PlayerPrefs.SetInt(keyTut, 1);
            int passedLevel = 0;
            if (GameClient.instance != null && GameClient.instance.UInfo != null)
            {
                passedLevel = GameClient.instance.UInfo.GetCurrentPassedLevel();
            }
            FalconSDKHikerInit.FunnelLog(passedLevel, FalconSDKHikerInit.ProgressFunnel, keyTut, step);
        }
#endif
#endif
    }

    public static void LogLevelStart(string level, int adaptiveDif, int bosster_use = 0, string current_gold = "")
    {
        LogEvent("level_start",
                new AnalyticsParameter("level", level),
                new AnalyticsParameter("current_gold", current_gold),
                new AnalyticsParameter("bosster_use", bosster_use),
                new AnalyticsParameter("adaptiveDif", adaptiveDif));
    }

    public static void LogLevelComplete(string levelName, int powerup_use, int time, int level_time, string secondsPlay, int adaptiveDif)
    {
        LogEvent("level_complete",
            new AnalyticsParameter("level", levelName),
            new AnalyticsParameter("powerup_use", powerup_use),
            new AnalyticsParameter("time", time),
            new AnalyticsParameter("level_time", level_time),
            new AnalyticsParameter("timeplayed", secondsPlay),
            new AnalyticsParameter("adaptiveDif", adaptiveDif));
        //LogEvent("level_end",
        //    new AnalyticsParameter("level_name", levelName),
        //    new AnalyticsParameter("success", true));
        LogEvent("af_level_achieved",
            new AnalyticsParameter("af_level", levelName));
    }
    public static void LogLevelFail(string levelName, int total_item, int complete_items, 
        int powerup_use, string reason, string failCount, int adaptiveDif, int time)
    {
        LogEvent("level_fail",
            new AnalyticsParameter("level", levelName),
            new AnalyticsParameter("total_item", total_item),
            new AnalyticsParameter("complete_items", complete_items),
            new AnalyticsParameter("powerup_use", powerup_use),
            new AnalyticsParameter("reason", reason),
            new AnalyticsParameter("failCount", failCount),
            new AnalyticsParameter("adaptiveDif", adaptiveDif),
            new AnalyticsParameter("time", time)
            );

        //LogEvent("level_end",
        //    new AnalyticsParameter("level_name", levelName),
        //    new AnalyticsParameter("success", false));
    }
    public static void LogNearWin(string level, int playCount, int nearWinCount, float fuuu_rate)
    {
        //LogEvent("near_win_data",
        //    new AnalyticsParameter("level", level),
        //    new AnalyticsParameter("num_of_tries", playCount),
        //    new AnalyticsParameter("num_of_nearwin", nearWinCount),
        //    new AnalyticsParameter("fuuu_rate", (int)Mathf.Round(fuuu_rate * 1000)),
        //    new AnalyticsParameter("count", 1));

        //LogEvent("near_win_data_level_" + level,
        //    new AnalyticsParameter("level", level),
        //    new AnalyticsParameter("num_of_tries", playCount),
        //    new AnalyticsParameter("num_of_nearwin", nearWinCount),
        //    new AnalyticsParameter("fuuu_rate", fuuu_rate));
    }
    // ================================================================================
    public static void LogPlayDiskDrop(string level)
    {
        LogEvent("play_disc_drop", new AnalyticsParameter("level", level));
    }
    public static void LogBeginerOpen(string level)
    {
        LogEvent("beginer_bundle_open", new AnalyticsParameter("level", level));
    }
    public static void LogVipOpen(string level)
    {
        LogEvent("vip_open", new AnalyticsParameter("level", level));
    }
    public static void LogNoAdOpen(string level)
    {
        LogEvent("no_ads_open", new AnalyticsParameter("level", level));
    }
    public static void LogShopOpen(string level)
    {
        LogEvent("shop_open", new AnalyticsParameter("level", level));
    }
    public static void LogKingFisherClaim(string level, int index)
    {
        LogEvent("king_fisher_free_claim", new AnalyticsParameter("level", level),
                                           new AnalyticsParameter("fisher_index", index));
    }
    // ================================================================================
    public static void LogShowEventGloryRush()
    {
        LogEvent("show_glory_rush");
    }
    public static void LogJoinEventGloryRush()
    {
        LogEvent("join_glory_rush");
    }
    public static void LogShowEventLuckyWheel()
    {
        LogEvent("show_lucky_wheel");
    }
    public static void LogJoinEventLuckyWheel()
    {
        LogEvent("join_lucky_wheel");
    }
}

[System.Serializable]
public class AnalyticsParameter
{
    public string Name { get; set; }
    public object Value { get; set; }

    public AnalyticsParameter(string name, object data)
    {
        this.Name = name;
        this.Value = data;
    }
}
