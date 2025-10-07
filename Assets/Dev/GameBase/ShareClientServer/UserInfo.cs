using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using DateTime = System.DateTime;
#if ANTICHEAT
using Int32 = CodeStage.AntiCheat.ObscuredTypes.ObscuredInt;
using Int64 = CodeStage.AntiCheat.ObscuredTypes.ObscuredLong;
#else
using Int32 = System.Int32;
using Int64 = System.Int64;
#endif

namespace Hiker.Networks.Data
{
    public enum ERarity
    {
        Common = 1,
        Uncommon = 2,
        Rare = 3,
        Epic,
        Legend
    }

    public class GamerData
    {
        public long GID;
        public string Token;
        public string Name;
        public string Lang;
        public string Platform;
        public DateTime RegisterTime;
        public DateTime LastLoginTime;

        public DateTime BanTime;
        public string BanMsg;

        public List<string> DisplayName;

        public int PurchaseCount;
        public long PurchaseValue;

        public string GetDisplayName()
        {
            if (DisplayName == null || DisplayName.Count == 0)
            {
                return string.Empty;
            }

            return Name;
        }
    }

    public class GTTG
    {
        public string Name;
        public long GID;
        public Int32 Val;
        public Int32 MaxVal;
        public DateTime LastUpdate;

        public bool IsFull() { return Val >= MaxVal; }

        public void UpdateByTime(DateTime timeUpdate, long cycleInSeconds)
        {
            var ts = timeUpdate - LastUpdate;
            long seconds = (long)ts.TotalSeconds;
            var numCycle = seconds / cycleInSeconds;
            int addCycle = numCycle < MaxVal ? (int)numCycle : MaxVal; // chong tran so do qua lau khong update

            //khi val > maxVal thi giu nguyen

            if (Val < MaxVal)
            {
                Val += addCycle;
                if (Val > MaxVal) Val = MaxVal;
            }
            LastUpdate = LastUpdate.AddSeconds(numCycle * cycleInSeconds);
        }
    }

    public class MaterialData
    {
        public long GID;
        public string Name;

        public Int64 Num;
    }

    public class ProgressData
    {
        public long GID;
        public Int32 CurLevel;
    }
    //public class CardCollectionsData
    //{
    //    public long GID;
    //    public Dictionary<string, CardCollectionData> Collections;
    //    public int CardPackAdsNum = 1;
    //    public int DaySave;
    //    public DateTime ExpireDate;
    //    //public CardCollectionsData()
    //    //{
    //    //    Collections = new Dictionary<string, CardCollectionData>();
    //    //    foreach (var cp in ConfigManager.cardCollectionConfigs)
    //    //    {
    //    //        CardCollectionData _d = new CardCollectionData();
    //    //        _d.CodeName = cp.Key;
    //    //        Collections.Add(cp.Key, _d);
    //    //    }
    //    //}
    //}
    //public class CardCollectionData
    //{
    //    public string CodeName;
    //    public bool Claimed;
    //}
    public class UserDisplay
    {
        public long GID;
        public string Name;
        /// <summary>
        /// Nationality
        /// </summary>
        public string NA;
        /// <summary>
        /// Avatar
        /// </summary>
        public string Ava;
        /// <summary>
        /// Frame
        /// </summary>
        public string Fra;
        /// <summary>
        /// Medal
        /// </summary>
        public string Med;
        public int Vip = 0;
        public int Progress;
    }

    public class UpdateResourceLog
    {
        public string ID;
        public string Name;
        public long GID;
        public DateTime Time;
        public long Num;
        public string Desc;
    }

    //public class RushRacingData
    //{
    //    public long GID;
    //    public DateTime StartTime;
    //    public DateTime EndTime;

    //    public int Target;

    //    public UserDisplay[] Others;
    //    public int Claimed;
    //    public CardReward[] Rewards;
    //}

    public class WinStreak2Data
    {
        public long GID;
        public int StartLevel;
        public int StreakLevel;
        public int[] ClaimedLevel;
        public DateTime EndTime;
        public CardReward[] Rewards;
        public int[] LevelRewards;
    }

    //public class TopNationData
    //{
    //    public List<NationScore> nations;
    //    public Dictionary<string, List<UserDisplay>> topPlayer;
    //}

    public class NationScore
    {
        public string NA;
        public long Score;
    }

    //public class LuckyWheelData
    //{
    //    public long GID;
    //    public DateTime StartTime;
    //    public DateTime EndTime;

    //    public CardReward[] AllRewards;
    //    public int[] LevelClaimReward;
    //    public List<int> CheatRewards;

    //    public int StartLevel;
    //    public int ClaimedReward;
    //}

    public class BattlePassData
    {
        public string ID;
        public long GID;
        public bool IsPremium;
        public string ItemName;

        public DateTime StartTime;
        public DateTime EndTime;

        public long TotalScore;
        public Dictionary<string, int> FreeClaims;
        public Dictionary<string, int> PremiumClaims;
        public bool FinalClaim;
        public bool LastBPChecked;

        //Data Khong Can Luu
        //public BattlePassConfig Config;

        public bool IsFreeClaimed(int index)
        {
            return FreeClaims.ContainsKey(index.ToString()) && FreeClaims[index.ToString()] > 0;
        }
        public bool IsPremiumClaimed(int index)
        {
            return PremiumClaims.ContainsKey(index.ToString()) && PremiumClaims[index.ToString()] > 0;
        }
        public bool FinalClaimed()
        {
            return FinalClaim;
        }

        public bool HasUnclaimItem()
        {
            /*int level = Config.GetLevelIdxByScore(TotalScore);
            for (int i = 0; i <= level; ++i)
            {
                string key = i.ToString();
                if (IsPremium)
                {
                    if (PremiumClaims.ContainsKey(key) == false || PremiumClaims[key] <= 0)
                    {
                        return true;
                    }
                }

                if (FreeClaims.ContainsKey(key) == false || FreeClaims[key] <= 0)
                {
                    return true;
                }
            }*/
            return false;
        }
    }

    public class UserInfo
    {
        public static readonly string[] ALL_PROPS = new string[]
        {
            "gamer",
            "gttg",
            "material",
            "offers",
            "mail",
            "progress",
            "rushracing",
            "winstreak2",
            "custom",
            "battlepass"
        };

        public static readonly string[] RES_PROPS = new string[]
        {
            "gamer",
            "gttg",
            "material",
            "progress",
        };

        public long GID;

        public long ServerTimeTick;
        public GamerData Gamer;

        public List<GTTG> ListGTTGs;
        public List<MailData> ListMails;
        public List<MaterialData> ListMaterials;

        public List<OfferStoreData> ListOffers;

        public ProgressData Progress;
        public UserDisplay Display;
        //public RushRacingData Racing;
        public JsonData CustomData;

        public WinStreak2Data WinStreak2;
        //public LuckyWheelData LuckyWheel;
        //public CardCollectionsData CardCollections;

        public BattlePassData BattlePass;

        /// <summary>
        /// List Reward to display at client
        /// </summary>
        public List<GeneralReward> Rewards = new List<GeneralReward>();

        //public TopNationData topNation;

        public WinStreak2Data IncreaseWinStreak(int curLevel)
        {
            if (WinStreak2 == null)
            {
                return null;
            }
            WinStreak2Data data = WinStreak2;

            if (data.StreakLevel == 0)
            {
                data.StartLevel = curLevel;
            }

            data.StreakLevel++;

            return data;
        }

        public WinStreak2Data ResetWinStreak()
        {
            if (WinStreak2 == null)
            {
                return null;
            }

            WinStreak2.StreakLevel = 0;


            return WinStreak2;
        }

        public WinStreak2Data DownWinstreak()
        {
            if (WinStreak2 == null)
            {
                return null;
            }

            bool reset = false;
            for (int i = WinStreak2.LevelRewards.Length - 1; i >= 0; --i)
            {
                var l = WinStreak2.LevelRewards[i];
                if (l <= WinStreak2.StreakLevel)
                {
                    WinStreak2.StreakLevel = l;
                    reset = true;
                    break;
                }
            }

            if (reset == false)
            {
                WinStreak2.StreakLevel = 0;
            }


            return WinStreak2;
        }

        public void Update(UserInfo other)
        {
            if (other != null)
            {
                if (other.Gamer != null)
                {
                    this.Gamer = other.Gamer;
                }

                if (other.ListGTTGs != null)
                {
                    this.ListGTTGs = other.ListGTTGs;
                }

                if (other.ListMaterials != null)
                {
                    this.ListMaterials = other.ListMaterials;
                }

                if (other.ListMails != null)
                {
                    this.ListMails = other.ListMails;
                }

                if (other.ListOffers != null)
                {
                    this.ListOffers = other.ListOffers;
                }

                if (other.Progress != null)
                {
                    this.Progress = other.Progress;
                }

                //if (other.Racing != null)
                //{
                //    this.Racing = other.Racing;
                //}
                //if (other.CardCollections != null)
                //{
                //    this.CardCollections = other.CardCollections;
                //}

                if (other.WinStreak2 != null)
                {
                    this.WinStreak2 = other.WinStreak2;
                }

                //if (other.LuckyWheel != null)
                //{
                //    this.LuckyWheel = other.LuckyWheel;
                //}

                if (other.BattlePass != null)
                {
                    this.BattlePass = other.BattlePass;
                }

                if (other.Rewards.Count > 0)
                {
                    this.Rewards.AddRange(other.Rewards);
                }

                if (other.CustomData != null)
                {
                    this.CustomData = other.CustomData;
                    Hiker.HikerLog.LogDebugOnly("Update network customData " + LitJson.JsonMapper.ToJson(this.CustomData));
                }

                //if(other.topNation != null)
                //{
                //    this.topNation = other.topNation;
                //}

                if (GID == 0 && other.GID != 0)
                {
                    GID = other.GID;
                }
            }
        }
    }

}
