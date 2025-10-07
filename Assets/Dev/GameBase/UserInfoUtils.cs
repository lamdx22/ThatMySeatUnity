using Hiker.GUI;
using Hiker.Networks.Data;
using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class UserInfoUtils
{
    public class TutorialData
    {
        public List<int> CompleteIndexs;
    }
    public class TreasureClimbData
    {
        public int Level;
        public DateTime JoinTime;
        public int PlayerCount;
    }

    public class ChiefToolInfo
    {
        public int Level;
    }

    public class DailyBonusInfo
    {
        public int Turn;
        public int LastDay;
        public CardReward[] Rewards;
    }

    public class FreeAdsPackageInfo
    {
        public string Name;
        public int BuyCount;
        public DateTime LastPurchase = TimeUtils.Now.AddYears(-1);
    }

    public class DailyCounterInfo
    {
        public int LastDay;
        public Dictionary<string, int> Counters;
    }

    public static readonly ChiefToolInfo DefaultChiefTool = new ChiefToolInfo
    {
        Level = 0,
    };

    public class CollectionData
    {
        public Dictionary<string, int> LevelClaimed;
    }

    public static BattlePassData GetBattlePassData(this UserInfo uInfo)
    {
        if (uInfo == null) return null;
        if (uInfo.BattlePass == null) return null;

        return uInfo.BattlePass;
    }

    public static FreeAdsPackageInfo GetFreeAdPackageData(this UserInfo uInfo, string packageName)
    {
        if (uInfo == null) return null;

        var data = uInfo.EnsureHaveFreePackageData();
        if (data.Contains(packageName) == false || data[packageName] == null)
        {
            data[packageName] = new JsonData();
        }

        var pkg = data[packageName];

        var re = new FreeAdsPackageInfo()
        {
            Name = packageName
        };
        
        if (pkg.Contains("BuyCount") == false)
        {
            pkg["BuyCount"] = 0;
        }

        if (pkg.Contains("LastPurchase") == false)
        {
            pkg["LastPurchase"] = TimeUtils.Now.AddYears(-1).Ticks;
        }

        re.BuyCount = pkg["BuyCount"].ToInt();
        re.LastPurchase = new DateTime(pkg["LastPurchase"].ToLong(), DateTimeKind.Utc);

        return re;
    }

    public static void UpdateFreePackageInfo(this UserInfo uInfo, FreeAdsPackageInfo info)
    {
        if (uInfo == null) return;

        JsonData data = uInfo.EnsureHaveFreePackageData();
        JsonData json = null;
        if (data.Contains(info.Name) == false || data[info.Name] == null)
        {
            json = new JsonData();
            data[info.Name] = json;
        }
        else
        {
            json = data[info.Name];
        }

        json["BuyCount"] = info.BuyCount;
        json["LastPurchase"] = info.LastPurchase.Ticks;

        uInfo.CustomData["FreePackage"] = data;
    }

    public static long GetGamerCounter(this UserInfo uInfo, string counter, long defaultVal = 0)
    {
        var data = uInfo.EnsureHaveGamerCountersData();
        if (data == null || data.Contains(counter) == false)
        {
            return defaultVal;
        }
        else
        {
            return data[counter].ToLong();
        }
    }
    public static void IncGamerCounter(this UserInfo uInfo, string counter, long incVal, long defaultVal = 0)
    {
        var data = uInfo.EnsureHaveGamerCountersData();
        if (data.Contains(counter) == false)
        {
            data[counter] = defaultVal + incVal;
        }
        else
        {
            var curVal = data[counter].ToLong();
            data[counter] = curVal + incVal;
        }
        uInfo.CustomData["Counter"] = data;
    }
    public static void SetGamerCounter(this UserInfo uInfo, string counter, long newVal)
    {
        var data = uInfo.EnsureHaveGamerCountersData();
        data[counter] = newVal;

        uInfo.CustomData["Counter"] = data;
    }

    public static DailyCounterInfo GetDailyCounterInfo(this UserInfo uInfo)
    {
        var data = uInfo.EnsureHaveDailyCountersData();

        var re = new DailyCounterInfo();

        if (data == null)
        {
            re.LastDay = TimeUtils.Now.DayOfYear - 1;
            re.Counters = new Dictionary<string, int>();
        }
        else
        {
            if (data.Contains("LastDay"))
            {
                re.LastDay = data["LastDay"].ToInt();
            }

            if (data.Contains("Counters"))
            {
                var jsonCounters = data["Counters"];
                re.Counters = new Dictionary<string, int>();

                foreach (string c in jsonCounters.GetKeys())
                {
                    re.Counters.Add(c, jsonCounters[c].ToInt());
                }
            }
            else
            {
                re.Counters = new Dictionary<string, int>();
            }
        }

        if (re.LastDay != TimeUtils.Now.DayOfYear)
        {
            if (re.Counters.Count > 0)
            {
                foreach (var c in re.Counters.Keys.ToArray())
                {
                    re.Counters[c] = 0;
                }
            }

            re.LastDay = TimeUtils.Now.DayOfYear;
            ReplaceDailyCounters(uInfo, re);
        }

        return re;
    }

    public static void ReplaceDailyCounters(this UserInfo uInfo, DailyCounterInfo dInfo)
    {
        if (uInfo == null) return;

        var data = uInfo.EnsureHaveDailyCountersData();

        data["LastDay"] = dInfo.LastDay;
        if (dInfo.Counters != null && dInfo.Counters.Count > 0)
        {
            var jsonCounter = new JsonData();
            jsonCounter.SetJsonType(JsonType.Object);
            foreach (var c in dInfo.Counters.Keys)
            {
                jsonCounter[c] = dInfo.Counters[c];
            }
            data["Counters"] = jsonCounter;
        }

        uInfo.CustomData["DailyCounters"] = data;
    }

    public static ChiefToolInfo GetChiefToolInfo(this UserInfo uInfo)
    {
        var data = uInfo.EnsureHaveChiefToolData();
        if (data == null) return DefaultChiefTool;

        var re = new ChiefToolInfo()
        {
            Level = 0,
        };
        if (data.Contains("Level"))
        {
            re.Level = data["Level"].ToInt();
        }
        
        return re;
    }

    public static void UpdateChiefTool(this UserInfo uInfo, ChiefToolInfo chiefToolInfo)
    {
        if (uInfo == null) return;

        var data = uInfo.EnsureHaveChiefToolData();

        data["Level"] = chiefToolInfo.Level;

        uInfo.CustomData["ChiefTool"] = data;
    }

    public static bool IsNoAdsToDay(this UserInfo uInfo)
    {
        if (uInfo == null) return false;

        var curMat = uInfo.GetCurrentMaterial(GameResource.NoAds);
        var curMatVIP = uInfo.GetCurrentMaterial(GameResource.VIP);

        if (curMat == null || curMat.Num < 1)
        {
            if (curMatVIP == null || curMatVIP.Num < 1)
            {
                return false;
            }
        }
        return true;
    }

    public static bool IsAvatarUnlocked(this UserInfo uInfo, string avatar)
    {
        if (uInfo == null) return false;
        var curMat = uInfo.GetCurrentMaterial(string.Format("{0}{1}", "AVA_", avatar));
        if (curMat == null || curMat.Num < 1)
        {
            return false;
        }
        return true;
    }

    public static bool IsFramesUnlocked(this UserInfo uInfo, string frame)
    {
        if (uInfo == null) return false;
        var curMat = uInfo.GetCurrentMaterial(frame);
        if (curMat == null || curMat.Num < 1)
        {
            return false;
        }
        return true;
    }

    public static JsonData EnsureHaveCustomData(this UserInfo uInfo)
    {
        if (uInfo.CustomData == null)
        {
            uInfo.CustomData = new JsonData();
            uInfo.CustomData.SetJsonType(JsonType.Object);
        }
        return uInfo.CustomData;
    }
    public static JsonData EnsureHaveDailyBonusData(this UserInfo uInfo)
    {
        var customData = uInfo.EnsureHaveCustomData();
        if (customData.Contains("DailyBonus") == false || customData["DailyBonus"] == null)
        {
            customData["DailyBonus"] = new JsonData();
            customData["DailyBonus"].SetJsonType(JsonType.Object);
        }

        return customData["DailyBonus"];
    }
    public static JsonData EnsureHaveDailyCountersData(this UserInfo uInfo)
    {
        var customData = uInfo.EnsureHaveCustomData();
        if (customData.Contains("DailyCounters") == false || customData["DailyCounters"] == null)
        {
            customData["DailyCounters"] = new JsonData();
            customData["DailyCounters"].SetJsonType(JsonType.Object);
        }

        return customData["DailyCounters"];
    }
    public static JsonData EnsureHaveGamerCountersData(this UserInfo uInfo)
    {
        var customData = uInfo.EnsureHaveCustomData();
        if (customData.Contains("Counter") == false || customData["Counter"] == null)
        {
            customData["Counter"] = new JsonData();
            customData["Counter"].SetJsonType(JsonType.Object);
        }

        return customData["Counter"];
    }
    
    public static bool HasJoinExtraLife(this UserInfo uInfo)
    {
        var customData = uInfo.EnsureHaveCustomData();
        if (customData.Contains("JoinExtraLife") == false || customData["JoinExtraLife"] == null)
        {
            customData["JoinExtraLife"] = false;
        }
        return customData["JoinExtraLife"].ToBoolean();
    }
    public static void JoinExtraLife(this UserInfo uInfo)
    {
        var customData = uInfo.EnsureHaveCustomData();
        customData["JoinExtraLife"] = true;
    }
    public static int GetLevelExtraLife(this UserInfo uInfo)
    {
        var customData = uInfo.EnsureHaveCustomData();
        if (customData.Contains("LevelExtraLife") == false || customData["LevelExtraLife"] == null)
        {
            int level = 0;
            customData["LevelExtraLife"] = level;
        }
        return customData["LevelExtraLife"].ToInt();
    }
    public static void SaveLevelExtraLife(this UserInfo uInfo, int newLevel)
    {
        var customData = uInfo.EnsureHaveCustomData();
        customData["LevelExtraLife"] = newLevel;
    }
    public static JsonData EnsureHaveChiefToolData(this UserInfo uInfo)
    {
        var customData = uInfo.EnsureHaveCustomData();
        if (customData.Contains("ChiefTool") == false || customData["ChiefTool"] == null)
        {
            customData["ChiefTool"] = new JsonData();
            customData["ChiefTool"].SetJsonType(JsonType.Object);
        }

        return customData["ChiefTool"];
    }
    public static JsonData EnsureHaveBoosterData(this UserInfo uInfo)
    {
        var customData = uInfo.EnsureHaveCustomData();
        if (customData.Contains("Booster") == false || customData["Booster"] == null)
        {
            customData["Booster"] = new JsonData();
            customData["Booster"].SetJsonType(JsonType.Object);
        }

        return customData["Booster"];
    }
    public static JsonData EnsureHaveFreePackageData(this UserInfo uInfo)
    {
        var customData = uInfo.EnsureHaveCustomData();
        if (customData.Contains("FreePackage") == false || customData["FreePackage"] == null)
        {
            customData["FreePackage"] = new JsonData();
            customData["FreePackage"].SetJsonType(JsonType.Object);
        }

        return customData["FreePackage"];
    }
    public static JsonData EnsureHaveChallengesData(this UserInfo uInfo)
    {
        var data = uInfo.EnsureHaveCustomData();

        if (data.Contains("Challenges") == false || data["Challenges"] == null)
        {
            data["Challenges"] = new JsonData();
            data["Challenges"].SetJsonType(JsonType.Object);
        }

        return data["Challenges"];
    }
    public static long LimitedOfferExpireTime(this UserInfo uInfo)
    {
        var customData = uInfo.EnsureHaveCustomData();
        if (customData.Contains("LimitedTime") == false || customData["LimitedTime"] == null)
        {
            customData["LimitedTime"] = -1;
        }
        return customData["LimitedTime"].ToLong();
    }

    public static long VIPStartTime(this UserInfo uInfo)
    {
        var customData = uInfo.EnsureHaveCustomData();
        if (customData.Contains("VIPStartTime") == false || customData["VIPStartTime"] == null)
        {
            customData["VIPStartTime"] = 0;
        }
        return customData["VIPStartTime"].ToLong();
    }

    public static long LastDailyVIPDate(this UserInfo uInfo)
    {
        var customData = uInfo.EnsureHaveCustomData();
        if (customData.Contains("LastDailyVIPDate") == false || customData["LastDailyVIPDate"] == null)
        {
            customData["LastDailyVIPDate"] = 0;
        }
        return customData["LastDailyVIPDate"].ToLong();
    }

    private static JsonData EnsureHaveCollectionData(this UserInfo uInfo)
    {
        var data = uInfo.EnsureHaveCustomData();

        if (data.Contains("CollectionData") == false || data["CollectionData"] == null)
        {
            data["CollectionData"] = new JsonData();
            data["CollectionData"].SetJsonType(JsonType.Object);
        }

        return data["CollectionData"];
    }

    public static int GetCollectionClaimed(this UserInfo uInfo, int index)
    {
        var data = uInfo.EnsureHaveCollectionData();
        if(data == null || data.Contains("LevelClaimed") == false)
        {
            return 0;
        }
        if (data["LevelClaimed"].Contains(index.ToString()) == false)
        {
            return 0;
        }

        return data["LevelClaimed"][index.ToString()].ToInt();
    }

    public static void SetCollectionClaim(this UserInfo uInfo, int index, int status)
    {
        var data = uInfo.EnsureHaveCollectionData();
        if (data.Contains("LevelClaimed") == false)
        {
            data["LevelClaimed"] = new JsonData();
            data["LevelClaimed"].SetJsonType(JsonType.Object);
        }
        data["LevelClaimed"][index.ToString()] = status;

        uInfo.CustomData["CollectionData"] = data;
    }

    private static JsonData EnsureHaveTreasureClimbData(this UserInfo uInfo)
    {
        var data = uInfo.EnsureHaveCustomData();

        if (data.Contains("TreasureClimb") == false || data["TreasureClimb"] == null)
        {
            data["TreasureClimb"] = new JsonData();
            data["TreasureClimb"].SetJsonType(JsonType.Object);
        }
        if (data["TreasureClimb"].Contains("Level") == false)
        {
            data["TreasureClimb"]["Level"] = 0;
        }
        if (data["TreasureClimb"].Contains("JoinTime") == false)
        {
            data["TreasureClimb"]["JoinTime"] = 0;
        }
        if (data["TreasureClimb"].Contains("PlayerCount") == false)
        {
            data["TreasureClimb"]["PlayerCount"] = 0;
        }

        return data["TreasureClimb"];
    }

    public static void UpdateTreasureClimbData(this UserInfo uInfo, TreasureClimbData treasureData)
    {
        if (uInfo == null) return;

        var data = uInfo.EnsureHaveTreasureClimbData();

        data["Level"] = treasureData.Level;
        data["JoinTime"] = treasureData.JoinTime.Ticks;
        data["PlayerCount"] = treasureData.PlayerCount;

        uInfo.CustomData["TreasureClimb"] = data;
    }

    public static TreasureClimbData GetTreasureClimbData(this UserInfo uInfo)
    {
        var data = uInfo.EnsureHaveTreasureClimbData();

        TreasureClimbData climbData = new TreasureClimbData()
        {
            Level = data["Level"].ToInt(),
            JoinTime = new DateTime(data["JoinTime"].ToLong(), DateTimeKind.Utc),
            PlayerCount = data["PlayerCount"].ToInt()
        };

        return climbData;
    }
    public static TutorialData GetTutorialData(this UserInfo uInfo)
    {
        var customData = uInfo.EnsureHaveCustomData();

        if (customData.Contains("TutorialData") == false || customData["TutorialData"] == null)
        {
            TutorialData newData = new TutorialData();
            newData.CompleteIndexs = new List<int>();
            string JSON = JsonMapper.ToJson(newData);
            customData["TutorialData"] = JSON;
            GameClient.Instance.SaveUserInfo();
            return newData;
        }
        else
        {
            string JSON = customData["TutorialData"].ToString();
            TutorialData data = JsonMapper.ToObject<TutorialData>(JSON);
            return data;
        }
    }
    public static void SaveTutorialData(this UserInfo uInfo, TutorialData data)
    {
        var customData = uInfo.EnsureHaveCustomData();
        string json = JsonMapper.ToJson(data);
        customData["TutorialData"] = json;
        GameClient.Instance.SaveUserInfo();
    }
    public static long GetCurrentGold(this UserInfo uInfo)
    {
        var gold = uInfo.GetCurrentMaterial(GameResource.GoldName);
        if (gold == null) return 0;
        return gold.Num;
    }
    public static bool AddGold(this UserInfo uInfo, long addGold)
    {
        return uInfo.AddMaterial(GameResource.GoldName, addGold);
    }

    public static bool VerifyEnoughGold(this UserInfo uInfo, long goldCost)
    {
        var re = uInfo.GetCurrentGold() >= goldCost;
        if (re == false)
        {
            PopupMessage.Create(MessagePopupType.TEXT, Localization.Get("NotEnoughGold"));
            //PopupPurchaseGold.Create(true);
        }
        return re;
    }
    public static bool VerifyEnoughAdsTicket(this UserInfo uInfo, long num)
    {
        var skipAdData = uInfo.GetCurrentMaterial(GameResource.AdsTicket);

        var re = skipAdData != null && skipAdData.Num >= num;
        if (re == false)
        {
            //PopupMessage.Create(MessagePopupType.TEXT, Localization.Get("NotEnoughGold"));
            //PopupPurchaseSkipAds.Create(true);
        }
        return re;
    }

    public static GTTG UpdateGTTG(this UserInfo uInfo, GTTG gttg, DateTime now)
    {
        if (gttg == null) return null;

        var cfg = ConfigManager.GetGiaTriThoiGianConfig(gttg.Name);

        if (gttg != null && cfg != null)
        {
            gttg.UpdateByTime(now, 3600 / cfg.RegenPerHour);
        }
        return gttg;
    }
    public static GTTG UpdateGTTG(this UserInfo uInfo, string valueName, DateTime now)
    {
        var gttg = uInfo.ListGTTGs.Find(e => e.Name == valueName);
        return UpdateGTTG(uInfo, gttg, now);
    }

    public static bool VerifyEnoughGTTG(this UserInfo uInfo, string valueName, int require)
    {
        var gttg = uInfo.ListGTTGs.Find(e => e.Name == valueName);
        var cfg = ConfigManager.GetGiaTriThoiGianConfig(valueName);

        var re = gttg != null && gttg.Val >= require;

        if (re == false)
        {
            if (valueName == GameResource.TheLucName)
            {
                var theLucUnlimit = uInfo.GetCurrentMaterial(GameResource.TheLucUnlimit);
                if (theLucUnlimit == null || theLucUnlimit.Num <= 0)
                {
                    //PopupHetTheLuc.Create();
                    PopupMessage.Create(MessagePopupType.TEXT, Localization.Get("NotEnough" + valueName));
                }
                else
                {
                    return true;
                }
            }
            else
            {
                PopupMessage.Create(MessagePopupType.TEXT, Localization.Get("NotEnough" + valueName));
            }
        }
        return re;
    }

    public static int GetCurrentPassedLevel(this UserInfo uInfo)
    {
        if (uInfo == null) return 0;
        if (uInfo.Progress != null) return uInfo.Progress.CurLevel;
        else return 0;
    }

    public static MaterialData GetCurrentMaterial(this UserInfo uInfo, string resName)
    {
        if (uInfo == null) return null;
        if (uInfo.ListMaterials == null || uInfo.ListMaterials.Count == 0)
        {
            return null;
        }

        for (int i = 0; i < uInfo.ListMaterials.Count; i++)
        {
            var mat = uInfo.ListMaterials[i];
            if (mat != null && mat.Name == resName)
            {
                return mat;
            }
        }
        return null;
    }

    public static bool AddMaterial(this UserInfo uInfo, string name, long addNum)
    {
        var curMat = uInfo.GetCurrentMaterial(name);
        if (curMat == null)
        {
            uInfo.ListMaterials.Add(new MaterialData
            {
                GID = uInfo.GID,
                Name = name,
                Num = addNum
            });
        }
        else
        {
            curMat.Num += addNum;
        }

        return true;
    }
    public static bool TraThuong(this UserInfo uInfo, CardReward reward, string desc)
    {
        if (reward != null)
        {
            var srvTime = GameClient.Instance.ServerTime;

            foreach (var r in reward.Keys)
            {
                var cfg = ConfigManager.GetGiaTriThoiGianConfig(r);
                if (cfg == null)
                {
                    uInfo.AddMaterial(r, reward[r]);

                    /*GameClient.Instance.UpdatesResourceLog.Add(new Hiker.Networks.Data.UpdateResourceLog
                    {
                        GID = GameClient.Instance.GID,
                        ID = ConfigManager.GenerateGUID(),
                        Desc = desc,
                        Name = r,
                        Num = reward[r],
                        Time = srvTime,
                    });*/
                }
                else
                {
                    uInfo.AddGTTG(r, (int)reward[r]);
                    /*GameClient.Instance.UpdatesResourceLog.Add(new Hiker.Networks.Data.UpdateResourceLog
                    {
                        GID = GameClient.Instance.GID,
                        ID = ConfigManager.GenerateGUID(),
                        Desc = desc,
                        Name = r,
                        Num = reward[r],
                        Time = srvTime,
                    });*/
                }
            }

            GameClient.Instance.OnUpdateUserInfo();
            GameClient.Instance.SaveUserInfo();

            //if (Application.internetReachability != NetworkReachability.NotReachable)
            //{
            //    GameClient.instance.srvLayer.RequestUpdateResource((re) =>
            //    {
            //    }, true, true);
            //}
            return true;
        }
        return false;
    }

    public static bool AddGTTG(this UserInfo uInfo, string name, int numAdd)
    {
        var cfg = ConfigManager.GetGiaTriThoiGianConfig(name);
        if (cfg == null) return false;

        if (uInfo.ListGTTGs == null)
        {
            uInfo.ListGTTGs = new List<GTTG>();
        }

        var gttg = uInfo.ListGTTGs.Find(e => e.Name == name);
        if (gttg == null)
        {
            gttg = new GTTG
            {
                GID = uInfo.GID,
                Name = name,
                LastUpdate = DateTime.Now,
                Val = cfg.MaxValue + numAdd,
                MaxVal = cfg.MaxValue,
            };
        }
        else
        {
            gttg.Val += numAdd;
        }

        return true;
    }

    public static UserInfo GenerateDefaultUserInfo(string profileID)
    {
        UserInfo uInfo = new UserInfo();

        uInfo.Gamer = new GamerData()
        {
            Lang = ConfigManager.Language,
            GID = 0,
            Name = profileID,
            Token = string.Empty,
            RegisterTime = TimeUtils.Now,
            LastLoginTime = TimeUtils.Now,
        };

#if UNITY_ANDROID
        uInfo.Gamer.Platform = "android";
#elif UNITY_IOS
        uInfo.Gamer.Platform = "ios";
#endif

        uInfo.ListGTTGs = new List<GTTG>();
        var gttgCfg = ConfigManager.GetGiaTriThoiGianConfigs();
        if (gttgCfg != null)
        {
            for (int i = 0; i < gttgCfg.Length; ++i)
            {
                var cfg = gttgCfg[i];
                uInfo.ListGTTGs.Add(new GTTG
                {
                    GID = 0,
                    Name = cfg.Name,
                    Val = cfg.MaxValue,
                    MaxVal = cfg.MaxValue,
                    LastUpdate = TimeUtils.Now,
                });
            }
        }

        uInfo.ListMaterials = new List<MaterialData>();
        var startRes = ConfigManager.GetStartResources();
        if (startRes != null)
        {
            foreach (var k in startRes.Keys)
            {
                uInfo.ListMaterials.Add(new MaterialData
                {
                    GID = 0,
                    Name = k,
                    Num = startRes[k]
                });
            }
        }

        uInfo.ListMails = new List<MailData>();

        uInfo.ListOffers = new List<OfferStoreData>();

        uInfo.ServerTimeTick = TimeUtils.Now.Ticks;
        uInfo.GID = 0;

        uInfo.Progress = new ProgressData
        {
            GID = 0,
            CurLevel = 0,
        };

        return uInfo;
    }
}
