using System.Collections.Generic;

namespace Hiker.Networks.Data
{
    using System.Collections;
    using System.Collections.Specialized;
    using LitJson;
    public class ChestConfig
    {
        public int freeHour;
        public Dictionary<string, int> unlockKey;
        public int NumPseudoRandom;
        public string[] dropNames;
        public int[] dropRates;
    }

    public class CardReward : Dictionary<string, long>, IJsonWrapper
    {
        public const string GEM_CARD = "Gem";
        public const string GOLD_CARD = "Gold";
        public const string ADS_CARD = "Ads";

        public bool IsArray => false;

        public bool IsBoolean => false;

        public bool IsDouble => false;

        public bool IsInt => false;

        public bool IsLong => false;

        public bool IsObject => true;

        public bool IsString => false;

        public bool IsFixedSize => false;

        public bool IsReadOnly => false;

        public object this[int index] { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
        public void ToJson(JsonWriter writer)
        {
            ToJsonData().ToJson(writer);
        }
        public string ToJson()
        {
            return ToJsonData().ToJson();
        }

        public bool IsHaveRes()
        {
            if (ContainsKey(GEM_CARD) && this[GEM_CARD] > 0)
            {
                return true;
            }

            if (ContainsKey(GOLD_CARD) && this[GOLD_CARD] > 0)
            {
                return true;
            }

            return false;
        }
        public bool IsHaveAds()
        {
            if (ContainsKey(ADS_CARD) && this[ADS_CARD] > 0)
            {
                return true;
            }
            return false;
        }
        public bool IsHaveMaterial()
        {
            foreach (var s in Keys)
            {
                if (s.StartsWith("M_"))
                    return true;
            }

            return false;
        }

        public static bool IsResourceOrMaterial(string rewardKey)
        {
            //if (ConfigManager.Materials.ContainsKey(rewardKey))
            //{
            //    return true;
            //}

            if (rewardKey == CardReward.GEM_CARD ||
                rewardKey == CardReward.GOLD_CARD)
            {
                return true;
            }

            return false;
        }

        //public static bool IsGetBonusFromPremium(string rewardKey)
        //{
        //    if (rewardKey == "Gold" || rewardKey == "M_VuKhi" || rewardKey == "M_Mu" || rewardKey == "M_Giap" || rewardKey == "M_OffHand")
        //    {
        //        return true;
        //    }
        //    return false;
        //}

        public static bool IsRandomEquipment(string name)
        {
            if (name.StartsWith("RE_"))
            {
                return true;
            }
            return false;
        }

        public long GetGem() { return ContainsKey(GEM_CARD) ? this[GEM_CARD] : 0; }

        public long GetGold() { return ContainsKey(GOLD_CARD) ? this[GOLD_CARD] : 0; }

        //public int GetCargo() { return ContainsKey(CARGO_CARD) ? this[CARGO_CARD] : 0; }

        public void AddGem(long gem)
        {
            AddReward(GEM_CARD, gem);
        }

        public void AddGold(long gold)
        {
            AddReward(GOLD_CARD, gold);
        }

        //public void AddCargo(int cargo)
        //{
        //    AddReward(CARGO_CARD, cargo);
        //}

        //public void AddCargoBase(int cargoBase)
        //{
        //    AddReward(BASE_CARGO_CARD, cargoBase);
        //}

        //public void AddGoldBase(int goldbase)
        //{
        //    AddReward(BASE_GOLD_CARD, goldbase);
        //}

        //public void AddCargoBase(float baseCargoRate)
        //{
        //    AddReward(BASE_CARGO_CARD, (int)(baseCargoRate * 100));
        //}

        //public void AddGoldBase(float baseCargoRate)
        //{
        //    AddReward(BASE_GOLD_CARD, (int)(baseCargoRate * 100));
        //}

        //public int GetCargoFromBase(int baseCargo)
        //{
        //    if (ContainsKey(BASE_CARGO_CARD))
        //    {
        //        return (int)(baseCargo / 100f * this[BASE_CARGO_CARD]);
        //    }

        //    return 0;
        //}

        //public int GetGoldFromBase(int baseCargo)
        //{
        //    if (ContainsKey(BASE_GOLD_CARD))
        //    {
        //        return (int)(baseCargo / 100f * this[BASE_GOLD_CARD]);
        //    }

        //    return 0;
        //}

        public void AddReward(string key, long quantity)
        {
            if (ContainsKey(key))
            {
                this[key] += quantity;
            }
            else
            {
                this[key] = quantity;
            }
        }

        public virtual void ToJsonData(JsonData data)
        {
            foreach (var k in Keys)
            {
                //if (this[k] > 0)
                {
                    data[k] = this[k];
                }
            }
        }
        public JsonData ToJsonData()
        {
            JsonData result = new JsonData();
            result.SetJsonType(JsonType.Object);
            ToJsonData(result);

            return result;
        }

        public void MergeReward(CardReward reward)
        {
            foreach (var c in reward.Keys)
            {
                if (ContainsKey(c))
                {
                    this[c] += reward[c];
                }
                else
                {
                    this.Add(c, reward[c]);
                }
            }
        }

        public bool GetBoolean()
        {
            throw new System.NotImplementedException();
        }

        public double GetDouble()
        {
            throw new System.NotImplementedException();
        }

        public int GetInt()
        {
            throw new System.NotImplementedException();
        }

        public JsonType GetJsonType()
        {
            throw new System.NotImplementedException();
        }

        public long GetLong()
        {
            throw new System.NotImplementedException();
        }

        public string GetString()
        {
            throw new System.NotImplementedException();
        }

        public void SetBoolean(bool val)
        {
            throw new System.NotImplementedException();
        }

        public void SetDouble(double val)
        {
            throw new System.NotImplementedException();
        }

        public void SetInt(int val)
        {
            throw new System.NotImplementedException();
        }

        public void SetJsonType(JsonType type)
        {
            throw new System.NotImplementedException();
        }

        public void SetLong(long val)
        {
            throw new System.NotImplementedException();
        }

        public void SetString(string val)
        {
            throw new System.NotImplementedException();
        }

        public int Add(object value)
        {
            throw new System.NotImplementedException();
        }

        public bool Contains(object value)
        {
            return ContainsKey((string)value);
        }

        public int IndexOf(object value)
        {
            throw new System.NotImplementedException();
        }

        public void Insert(int index, object value)
        {
            throw new System.NotImplementedException();
        }

        public void Remove(object value)
        {
            (this as Dictionary<string, long>).Remove((string)value);
        }

        public void RemoveAt(int index)
        {
            throw new System.NotImplementedException();
        }

        IDictionaryEnumerator IOrderedDictionary.GetEnumerator()
        {
            throw new System.NotImplementedException();
        }

        public void Insert(int index, object key, object value)
        {
            throw new System.NotImplementedException();
        }

        public CardReward(CardReward reward)
        {
            this.MergeReward(reward);
        }

        public CardReward(JsonData json)
        {
            foreach (string s in json.GetKeys())
            {
                if (json[s].IsInt || json[s].IsLong)
                {
                    this.Add(s, (long)json[s]);
                }
            }
        }
        public CardReward() { }

        //public static CardReward FromOldRewardData(RewardData reward)
        //{
        //    CardReward result = new CardReward();
        //    if (reward.GetGold() > 0)
        //    {
        //        result.AddGold(reward.GetGold());
        //    }

        //    if (reward.GetGem() > 0)
        //    {
        //        result.AddGem(reward.GetGem());
        //    }

        //    if (reward.GetCargo() > 0)
        //    {
        //        result.AddCargo(reward.GetCargo());
        //    }

        //    if (reward.materials != null)
        //    {
        //        foreach (var s in reward.materials)
        //        {
        //            result.Add(s.Key, s.Value);
        //        }
        //    }

        //    return result;
        //}

        //public static implicit operator CardReward(RewardData data)
        //{
        //    return CardReward.FromOldRewardData(data);
        //}
    }

    public class ChestReward : CardReward
    {
        public Dictionary<string, string> Titles;
        public string Name;

        public override void ToJsonData(JsonData result)
        {
            result["Name"] = Name;

            base.ToJsonData(result);

            if (Titles != null && Titles.Count > 0)
            {
                var jsonTitles = new JsonData();
                foreach (var s in Titles.Keys)
                {
                    jsonTitles[s] = Titles[s];
                }
                result["Titles"] = jsonTitles;
            }
        }

        public ChestReward(JsonData json) : base(json)
        {
            this.Name = json["Name"].ToString();
            if (json.Contains("Titles"))
            {
                var jsonTitles = json["Titles"];

                if (jsonTitles != null && jsonTitles.Count > 0)
                {
                    this.Titles = new Dictionary<string, string>();
                    foreach (string s in jsonTitles.GetKeys())
                    {
                        this.Titles.Add(s, jsonTitles[s].ToString());
                    }
                }
            }
        }
        public ChestReward() { }

        public ChestReward(ChestReward reward) : base(reward)
        {
            if (reward.Titles != null)
            {
                this.Titles = new Dictionary<string, string>(reward.Titles);
            }
            this.Name = reward.Name;
        }
    }

    public class GeneralReward : CardReward
    {
        //public const string SOURCE_LEAGUE_UP = "LeagueUp";
        //public const string SOURCE_BATTLE_PASS = "BattlePass";
        //public const string SOURCE_CHEST_AMBUSH = "ChestAmbush";
        //public const string SOURCE_BATTLE = "Battle";
        //public const string SOURCE_BATTLE_ADS = "Battle_Ads";
        //public const string SOURCE_CAMPAIGN_ADS = "CAMPAIGN_ADS";
        //public const string SOURCE_IN_TOWN = "IN_TOWN";

        public ChestReward[] Chests;

        public Dictionary<string, string> Titles; // Custom Titles from Server, support multi-languages
        public string Name; // client se hien thi theo Localization.Get("Name")
        public string Source;

        public double GetTotalCoin()
        {
            double result = GetGem();

            if (Chests != null)
            {
                foreach (var s in Chests)
                {
                    result += s.GetGem();
                }
            }

            return result;
        }

        //public int GetTotalCargo()
        //{
        //    int result = GetCargo();

        //    if (Chests != null)
        //    {
        //        foreach (var s in Chests)
        //        {
        //            result += s.GetCargo();
        //        }
        //    }

        //    return result;
        //}

        public double GetTotalGold()
        {
            double result = GetGold();

            if (Chests != null)
            {
                foreach (var s in Chests)
                {
                    result += s.GetGold();
                }
            }

            return result;
        }
        public CardReward ShortenToCardReward()
        {
            CardReward newReward = new CardReward();
            if (Count > 0)
            {
                newReward.MergeReward(this);
            }

            if (Chests != null)
            {
                foreach (var chest in Chests)
                {
                    if (chest != null && chest.Count > 0)
                    {
                        newReward.MergeReward(chest);
                    }
                }
            }

            return newReward;
        }

        public override void ToJsonData(JsonData json)
        {
            base.ToJsonData(json);

            if (Chests != null && Chests.Length > 0)
            {
                var s = new JsonData();
                foreach (var c in Chests)
                {
                    s.Add(c.ToJsonData());
                }

                json["Chests"] = s;
            }

            if (string.IsNullOrEmpty(Source) == false)
            {
                json["Source"] = Source;
            }

            if (string.IsNullOrEmpty(Name) == false)
            {
                json["Name"] = Name;
            }

            if (Titles != null && Titles.Count > 0)
            {
                var jsonTitles = new JsonData();
                foreach (var s in Titles.Keys)
                {
                    jsonTitles[s] = Titles[s];
                }
                json["Titles"] = jsonTitles;
            }
        }

        public GeneralReward(JsonData json) : base(json)
        {
            if (json.Contains("Chests"))
            {
                var chestsJson = json["Chests"];
                if (chestsJson != null && chestsJson.Count > 0)
                {
                    this.Chests = new ChestReward[chestsJson.Count];

                    for (int i = 0; i < chestsJson.Count; ++i)
                    {
                        this.Chests[i] = new ChestReward(chestsJson[i]);
                    }
                }
            }

            if (json.Contains("Source"))
            {
                Source = json["Source"].ToString();
            }

            if (json.Contains("Name"))
            {
                Name = json["Name"].ToString();
            }

            if (json.Contains("Titles"))
            {
                var jsonTitles = json["Titles"];
                foreach (string t in jsonTitles.GetKeys())
                {
                    Titles.Add(t, jsonTitles[t].ToString());
                }
            }
        }

        public GeneralReward(ChestReward chest)
        {
            Chests = new ChestReward[] { chest };
        }

        public GeneralReward() { }

        public GeneralReward(CardReward reward) : base(reward)
        {
        }

        public GeneralReward(GeneralReward reward) : base(reward)
        {
            this.Name = reward.Name;
            this.Source = reward.Source;
            if (reward.Titles != null)
                this.Titles = new Dictionary<string, string>(reward.Titles);

            if (reward.Chests != null)
            {
                this.Chests = new ChestReward[reward.Chests.Length];

                for (int i = 0; i < reward.Chests.Length; ++i)
                {
                    this.Chests[i] = new ChestReward(reward.Chests[i]);
                }
            }
        }
    }
}
