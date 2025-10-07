using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Hiker.Networks;
using Hiker.Networks.Data;
using System;
public class ConfigManager : MonoBehaviour 
{
    public static ConfigManager Instance;
    public static string Language;
    public static bool Loaded;
    public static OtherConfig OtherConfig;
    public static List<IAPConfig> IAPConfigs;
    public static Dictionary<string, StoryConfig> StoryConfigs;
    public static Dictionary<string, DailyGiftConfig> DailyGiftConfigs;
    public static AvatarConfig avaConfig;
    public static Dictionary<string, Dictionary<string, OfferStoreConfig>> CashShopConfig;
    private void Awake()
    {
        Instance = this;
        ReadConfigs();
    }
    public void ReadConfigs()
    {
        TextAsset storyText = Resources.Load<TextAsset>("Configs/StoryConfigs");
        TextAsset otherText = Resources.Load<TextAsset>("Configs/OtherConfig");
        TextAsset iapText = Resources.Load<TextAsset>("Configs/IAPConfig");
        TextAsset avaText = Resources.Load<TextAsset>("Configs/AvatarConfig");
        TextAsset cashShopText = Resources.Load<TextAsset>("Configs/CashShop");
        TextAsset dailyGiftTxt = Resources.Load<TextAsset>("Configs/DailyGiftConfigs");

        OtherConfig = JsonMapper.ToObject<OtherConfig>(otherText.text);
        IAPConfigs = JsonMapper.ToObject<List<IAPConfig>>(iapText.text);
        avaConfig = JsonMapper.ToObject<AvatarConfig>(avaText.text);
        StoryConfigs = JsonMapper.ToObject<Dictionary<string, StoryConfig>>(storyText.text);
        DailyGiftConfigs = JsonMapper.ToObject<Dictionary<string, DailyGiftConfig>>(dailyGiftTxt.text);
        CashShopConfig = JsonMapper.ToObject<Dictionary<string, Dictionary<string, OfferStoreConfig>>>(cashShopText.text);
    }
    public const long UnlimitBound = 1000000000L;

    public static string GetResourceCountString(long res, bool canInfinite = true, bool getShorten = true)
    {
        if (res > UnlimitBound && canInfinite)
        {
            return Localization.Get("Infinite");
        }
        else
        if (res > 10000000 && getShorten)
        {
            return string.Format(Localization.Get("NumberSuffixM"), res / 1e6f);
        }
        else if (res > 10000 && getShorten)
        {
            return string.Format(Localization.Get("NumberSuffixK"), res / 1000f);
        }
        else
        {
            return res.ToString();
        }
    }

    public static string GetGoldShortenString(long gold, bool getShorten = true)
    {
        if (gold > 10000000 && getShorten)
        {
            return string.Format(Localization.Get("NumberSuffixM"), gold / 1e6f);
        }
        else if (gold > 10000 && getShorten)
        {
            return string.Format(Localization.Get("NumberSuffixK"), gold / 1000f);
        }
        else
        {
            return gold.ToString();
        }
    }
    public static CardReward GetStartResources()
    {
        return OtherConfig.StartResources;
    }
    public static GiaTriThoiGianConfig[] GetGiaTriThoiGianConfigs()
    {
        return OtherConfig.TimeBasedValues;
    }
    public static GiaTriThoiGianConfig GetGiaTriThoiGianConfig(string valueName)
    {
        if(OtherConfig.TimeBasedValues != null)
        {
            for (int i = 0; i < OtherConfig.TimeBasedValues.Length; ++i)
            {
                if (OtherConfig.TimeBasedValues[i].Name == valueName)
                {
                    return new GiaTriThoiGianConfig
                    {
                        MaxValue = OtherConfig.TimeBasedValues[i].MaxValue,
                        Name = valueName,
                        RegenPerHour = OtherConfig.TimeBasedValues[i].RegenPerHour
                    };
                }
            }
        }
        return null;
    }
    static readonly byte[] guidBuffer = new byte[16];
    public static string GenerateGUID()
    {
        var guid = System.Guid.NewGuid().TryWriteBytes(guidBuffer);

        return System.Convert.ToBase64String(guidBuffer).TrimEnd('=').Replace('/', '-').Replace('+', '-');
    }
    public static string GetKeyPrefUnlimitTime(long gid)
    {
        string key = "ThoiGianCheckTheLucUnlimit_" + gid;
        return key;
    }
    public static string GetStoreURL()
    {
#if UNITY_ANDROID
        string storeURL = OtherConfig.AndroidStore;
#elif UNITY_IOS
        string storeURL = OtherConfig.iOSStore;
#else
        string storeURL = OtherConfig.AndroidStore;
#endif
        return storeURL;
    }
    public static string GetShortenName(string displayName, int limitChar)
    {
        if (displayName.Length > limitChar)
        {
            return displayName.Substring(0, limitChar) + "..";
        }
        return displayName;
    }
    public static string GetTimeRemainStringNoDate(DateTime now, DateTime expireTime)
    {
        if (now < expireTime)
        {
            var ts = expireTime - now;
            if (ts.Days * 24 + ts.Hours <= 0)
            {
                return string.Format(Localization.Get("MinuteSecondLabel"), ts.Minutes, ts.Seconds);
            }
            return string.Format(Localization.Get("HourMinuteSecondLabel"), ts.Days * 24 + ts.Hours, ts.Minutes, ts.Seconds);
        }
        else
        {
            return string.Empty;
        }
    }

    public static string GetDefaultAvatar()
    {
        if (OtherConfig.DefaultAvatar == null) return string.Empty;

        if (OtherConfig.DefaultAvatar.Length > 0)
        {
            var r = UnityEngine.Random.Range(0, OtherConfig.DefaultAvatar.Length);
            return OtherConfig.DefaultAvatar[r].ToString();
        }
        else
        {
            return string.Empty;
        }
    }
    public static string GetDefaultFrame()
    {
        if (OtherConfig.DefaultFrame == null) return string.Empty;

        if (OtherConfig.DefaultFrame.Length > 0)
        {
            var r = UnityEngine.Random.Range(0, OtherConfig.DefaultFrame.Length);
            return OtherConfig.DefaultFrame[r].ToString();
        }
        else
        {
            return string.Empty;
        }
    }

    public static bool ValidateUserName(string name)
    {
        name = name.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > 15 || name.Length < 3)
            return false;

        if(OtherConfig.ReserveNames != null && OtherConfig.ReserveNames.Length > 0)
        {
            var nameArr = OtherConfig.ReserveNames;

            for (int i = 0; i < nameArr.Length; ++i)
            {
                if (string.Compare(name, nameArr[i].ToString(), true) == 0)
                {
                    return false;
                }
            }
        }
        return System.Text.RegularExpressions.Regex.IsMatch(name, @"\b(\w+ *)+");
    }

    public static string GetTimeResourceDisplay(long sec)
    {
        float h = sec / 3600f;

        if (h >= 1)
        {
            return string.Format(Localization.Get("ResTimeValueHour"), h);
        }
        else
        {
            float m = sec / 60f;
            if (m >= 1)
            {
                return string.Format(Localization.Get("ResTimeValueMinute"), m);
            }
            else
            {
                return string.Format(Localization.Get("ResTimeValueSecond"), sec);
            }
        }
    }

    public static string GetDisplayTimeSpanShort(TimeSpan ts)
    {
        if (ts.TotalHours > 25)
        {
            return string.Format(Localization.Get("DayHourTimeSpan"), ts.Days, ts.Hours);
        }
        else
        if (ts.TotalMinutes > 61)
        {
            return string.Format(Localization.Get("HourMinuteTimeSpan"), ts.Hours + ts.Days * 24, ts.Minutes);
        }
        else
        {
            return string.Format(Localization.Get("MinuteSecondsTimeSpan"), ts.Minutes + ts.Hours * 60, ts.Seconds);
        }
    }
}
public class StoryConfig
{
    public string StoryName;
    public int ComingSoon;
    public int LevelUnlock;
    public string[] CheckList;
    public CardReward Rewards;
}
public class DailyGiftConfig
{
    public string CodeName;
    public CardReward Rewards;
}
public class ClueConfig
{
    public string LevelPref;
    public List<string> Clues;
}
public class OtherConfig
{
    public int LevelMax;
    public int GetMoreTime;
    public int HomeLevelRequire;
    public string[] RestorePacks;
    public int IntersAdsCooldown; //by seconds
    public int AppOpenAdsCooldown; //by seconds
    public int SuggestHintInterval; //by seconds
    public string AndroidStore;
    public string iOSStore;
	public GiaTriThoiGianConfig[] TimeBasedValues;
    public CardReward StartResources;
    public int ExtraLifeLevelRequire;
    public int GoldPricePlayOn;
    public int GoldPriceStoryUnlock;
    public Dictionary<string, int> FeatureLevelRequires;    
    public string[] DefaultAvatar;
    public string[] DefaultFrame;
    public string[] ReserveNames;
    public int[] LevelsMode;
    public int[] LevelRewards;
    public Dictionary<string, CardReward> AvaUnlockByLevels;
    public int TreasureLevel;
    public int TreasureGold;
    public int TreasurePlayer;
    public int TreasureMinPlayer;
    public int GoldPriceRefillTheLuc;
    public int GoldPriceBuyHintMore;
    public int GoldPriceBuyEraserMore;
    public CardReward HintMoreByGold;
    public CardReward HintMoreByAd;
    public CardReward EraserMoreByGold;
    public CardReward EraserMoreByAd;
}
public class IAPConfig
{
    public string PackageName;
    public List<MaterialData> Rewards;
    public int ProductType;
}
public class GiaTriThoiGianConfig
{
    public string Name;
    public int MaxValue;
    public int RegenPerHour;
}
public enum FeatureType
{
    ExtraLife,
    TreasureClimb,
    DailyGift,
    Shop,
    Profile,
    Stories,
    RemoveADS,
    Eraser,
    Hint
}
public class AvatarConfig
{
    public string[] Norm;
    public string[] VIP;

    public string[] NormFrames;
    public string[] VIPFrames;

    public string GetRandomAva()
    {
        if(UnityEngine.Random.Range(0,2) == 0)
        {
            return Norm[UnityEngine.Random.Range(0, Norm.Length)];
        }
        else return VIP[UnityEngine.Random.Range(0, VIP.Length)];
    }
    public string GetRandomFrame()
    {
        if (UnityEngine.Random.Range(0, 2) == 0)
        {
            return NormFrames[UnityEngine.Random.Range(0, NormFrames.Length)];
        }
        else return VIPFrames[UnityEngine.Random.Range(0, VIPFrames.Length)];
    }
}