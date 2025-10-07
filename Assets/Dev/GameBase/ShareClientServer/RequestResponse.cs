using System.Collections.Generic;
using DateTime = System.DateTime;

namespace Hiker.Networks.Data
{
    public class GetUserInfoRequest : GIDRequest
    {
        public string[] Props;
    }

    public class DoiTenRequest : GIDRequest
    {
        public string newName;
    }

    public enum LoginType
    {
        DEVICE,
        GOOGLE,
        APPLE,
    }

    public class LoginRequest : GIDRequest
    {
        public int LoginType;
        public string DeviceID;
        public string SocialID;
        public string[] Datas;
        public UserInfo UInfo;
    }

    public class UserInfoResponse : ExDataBase
    {
        public UserInfo UInfo;
    }
    public class LoginResponse : UserInfoResponse
    {
        public string Token;
        public string BattleID;
    }

    public class RewardResponse : UserInfoResponse
    {
        public List<string> newIDs;
        public long gold = 0;
        public long coin = 0;
    }

    public class AssetBundleConfigResponse : ExDataBase
    {
        public string data;
        public int version;
        public int submitVer;
        public string blockchainNetworkType;
    }

    public class PurchaseRequestBase : GIDRequest
    {
        public DateTime puchaseTime;
        public string receipt;
        public string transID;
        public string password;//password for editor fix purchase bug
        public string missingId;
        public string orderId;
        public string packageName;
    }

    public class PurchaseResponse : UserInfoResponse
    {
        public string transID { get; set; }
        public bool checkMail; // check mail to receive full reward from purchase
        public bool isRestorePurchase = false;
        public bool isTest = false;
    }
    public class UnityIAPLogRequest : GIDRequest
    {
        public string transID;
        public string productID;
        public bool success;
    }

    public class AppsflyerValidateLogRequest : GIDRequest
    {
        public string transID;
        public string orderID;
        public bool success;
    }

    public class PurchaseWithAFResponse : UserInfoResponse
    {
        public bool rewardThisTime;
        public string productID;
        public string transID;
    }

    public class UpdateResourceRequest : GIDRequest
    {
        public string DeviceID;
        public string SocialID;
        public UpdateResourceLog[] Updates;
        public UserInfo UInfo;
    }
    public class UpdateResourceResponse : UserInfoResponse
    {
        public string[] updatedLogs;
    }

    public class SpinLuckyWheelResponse : UserInfoResponse
    {
        public int rewardIdx;
    }
    public class OpenCardPackRequest : GIDRequest
    {
        public string PackName;
    }
    public class OpenCardPackResponse : UserInfoResponse
    {
        public List<string> CardRewards;
        public List<int> cardNew;
        public List<int> cardDuplicate;
        public CardReward Rewards;
        public PurchaseResponse PurchaseResponse;
    }
    public class ClaimCollectionRewardRequest : GIDRequest
    {
        public string CollectionName;
        public bool IsCollectionSpecial;
    }
    public class ClaimCollectionRewardResponse : UserInfoResponse
    {
        public GeneralReward Rewards;
    }

    public class BattlePassRequest : UpdateResourceRequest
    {
        public int itemIdx;
        public bool isPremium;
    }

    public class BattlePassResponse : UserInfoResponse
    {
        public GeneralReward Rewards;
    }

    public class ClaimWinstreak2Request : UpdateResourceRequest
    {
        public int claimLvl;
    }
}

