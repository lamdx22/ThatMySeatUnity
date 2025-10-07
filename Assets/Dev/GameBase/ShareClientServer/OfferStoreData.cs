using DateTime = System.DateTime;
using System.Collections.Generic;

namespace Hiker.Networks.Data
{
    public class OfferStoreData
    {
        public long GID;
        public string PackageName;
        public short BonusRate;
        public int BuyCount;
        public int StockCount;
        public int AllTimeBuyCount;
        public DateTime ExpireTime;
    }

    public class OfferStoreConfig
    {
        public GeneralReward Content;

        public string StoreId;
        public Dictionary<string, string> Names;
        public Dictionary<string, string> Promo;
        public int PromoSale;
        public ERarity PromoRarity;
        public string Price;
        public int Cost;
        public short Bonus;
        public int Stock;
        public bool IsNonConsum;

        /// <summary>
        /// Dieu kien kich hoat FlashSale Offer
        /// Dictionary<FlashSaleConditionType, Param> 
        /// </summary>
        public Dictionary<string, string> FlashSaleCondition;
        public enum FlashSaleConditionType
        {
            CLEAR_CHAP,
            LOSE_BATTLE
        }

        public string GetName(string languague, string packageName)
        {
            if (Names != null && Names.Count > 0)
            {
                if (Names.ContainsKey(languague))
                {
                    return Names[languague];
                }
                else
                {
                    // return first available
                    var enumerator = Names.GetEnumerator();
                    enumerator.MoveNext(); // fix not show first line but null string
                    return enumerator.Current.Value;
                }
            }

#if SERVER_CODE
            return Localization.Get(string.Format("Offer_{0}_name", packageName), languague);
#else
            return Localization.Get(string.Format("Offer_{0}_name", packageName));
#endif
        }
    }

}