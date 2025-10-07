using Hiker.Networks;
using Hiker.Networks.Data;
using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Hiker.GUI;
public class GameClient : MonoBehaviour
{
    public static GameClient Instance;
    public ServerLayer srvLayer;
    public bool IsLogon { get; set; }
    public static int GameVersion { get { return HikerGameVersion.GameVersion; } }
    public static string GetGameVersionString()
    {
        return HikerGameVersion.GetGameVersionString();
    }
    public string GetConfigVersionString()
    {
        if (string.IsNullOrEmpty(ConfigVersion)) return string.Empty;
        var sp = ConfigVersion.Split('.');
        return sp[0];
    }
    public static string GetDisplayVersionString()
    {
/*hungnv #if UNITY_ANDROID && !UNITY_EDITOR
        string ver = AndroidNativeBride.GetPackageVersionCode(AndroidNativeBride.GetPackageName());
#if CHEAT_APK
        string gameVer = GameClient.GetGameVersionString() + ".c" + ver;
#else
        string gameVer = GameClient.GetGameVersionString() + ".b" + ver;
#endif
#else
        string gameVer = GameClient.GetGameVersionString();
#endif*/
        string gameVer = GameClient.GetGameVersionString();
        return gameVer;
    }
    public string ConfigVersion;
    public string LocalConfigVersion;
    public string Platform;
    public string DeviceID;
    public string SocialID;
    public long ServerTimeDiffTick { get; private set; }
    public long GID { get; private set; }
    public string AccessToken { get; private set; }
    public UserInfo UInfo { get; set; }
    public ThatMySeatData ThatMySeatData;
    public List<UpdateResourceLog> UpdatesResourceLog { get; set; } = new List<UpdateResourceLog>();
    public bool OfflineMode = true;
    public DateTime ServerTime
    {
        get
        {
            return GetServerTime(TimeUtils.Now);
        }
    }
    public DateTime GetServerTime(DateTime clientTime)
    {
        return (clientTime + new TimeSpan(ServerTimeDiffTick));
    }
    public DateTime LastTimeUpdateInfo { get; private set; }
    void Awake()
    {
        if (Instance != null)
        {
            //GameClient.instance.gameData = null;
            Destroy(this.gameObject);
            return;
        }
        Instance = this;

#if ANTICHEAT
        ImporterFunc<CodeStage.AntiCheat.ObscuredTypes.ObscuredInt, int> importerInt =
        delegate (CodeStage.AntiCheat.ObscuredTypes.ObscuredInt obj) {
            return obj.GetDecrypted();
        };

        ImporterFunc<CodeStage.AntiCheat.ObscuredTypes.ObscuredLong, long> importerLong =
            delegate (CodeStage.AntiCheat.ObscuredTypes.ObscuredLong obj) {
                return obj.GetDecrypted();
            };

        ExporterFunc<CodeStage.AntiCheat.ObscuredTypes.ObscuredInt> exporterInt =
            delegate (CodeStage.AntiCheat.ObscuredTypes.ObscuredInt obj, JsonWriter writer) {
                writer.Write(obj.GetDecrypted());
            };
        ExporterFunc<CodeStage.AntiCheat.ObscuredTypes.ObscuredLong> exporterLong =
            delegate (CodeStage.AntiCheat.ObscuredTypes.ObscuredLong obj, JsonWriter writer) {
                writer.Write(obj.GetDecrypted());
            };

        JsonMapper.RegisterImporter(importerInt);
        JsonMapper.RegisterImporter(importerLong);
        JsonMapper.RegisterExporter(exporterInt);
        JsonMapper.RegisterExporter(exporterLong);

        CodeStage.AntiCheat.Storage.ObscuredPrefs.lockToDevice =
            CodeStage.AntiCheat.Storage.ObscuredPrefs.DeviceLockLevel.Strict;

#endif

        if (srvLayer == null)
        {
            srvLayer = GetComponent<ServerLayer>();
        }

        GID = 0;

#if UNITY_ANDROID
        Platform = "android";
#elif UNITY_IOS
        Platform = "ios";
#else
        Platform = "windows";
#endif

        DeviceID = SystemInfo.deviceUniqueIdentifier;
        Input.multiTouchEnabled = false;

        DontDestroyOnLoad(this.gameObject);
    }
    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            SaveUserInfo();
            SaveUpdateLogs();
        }
    }
    private void OnApplicationQuit()
    {
        SaveUserInfo();
        SaveUpdateLogs();
    }
    public void LoadUserInfoFromPref(string profileID)
    {
        //var profileID = string.IsNullOrEmpty(socialID) ? deviceID : socialID;
#if ANTICHEAT
        var jsonUInfo = CodeStage.AntiCheat.Storage.ObscuredPrefs.GetString("UserInfo_" + profileID, string.Empty);
#else
        var jsonUInfo = PlayerPrefs.GetString("UserInfo_" + profileID, string.Empty);
#endif
#if DEBUG
        Debug.LogFormat("LoadUserInfoFromPref {0}\n{1}", profileID, jsonUInfo);
#endif
        if (string.IsNullOrEmpty(jsonUInfo))
        {
            UInfo = UserInfoUtils.GenerateDefaultUserInfo(profileID);

            //SaveUserInfo();
        }
        else
        {
            try
            {
                UInfo = LitJson.JsonMapper.ToObject<UserInfo>(jsonUInfo);
            }
            catch (System.Exception ex)
            {
                //Debug.LogError(ex.ToString());
                //Hungnv Hiker.HikerLog.LogDebugOnly("ERROR can not loaded saved info - " + ex.ToString(), "USERINFO", "red");

                UInfo = UserInfoUtils.GenerateDefaultUserInfo(profileID);

                //SaveUserInfo();
            }
        }

        UInfo.ServerTimeTick = TimeUtils.Now.Ticks;
        LastTimeUpdateInfo = TimeUtils.Now;
        UpdateUserInfo(UInfo, false);
    }
    public string ProfileID { get { return string.IsNullOrEmpty(SocialID) ? DeviceID : SocialID; } }
    public void SaveUserInfo()
    {
        if (UInfo == null) return;
        if (UInfo.Gamer == null) return;

        var profileID = ProfileID;
        if (string.IsNullOrEmpty(profileID)) return;

        string uInfoJson = LitJson.JsonMapper.ToJson(UInfo);

#if ANTICHEAT
        CodeStage.AntiCheat.Storage.ObscuredPrefs.SetString("UserInfo_" + profileID, uInfoJson);
#else
        PlayerPrefs.SetString("UserInfo_" + profileID, uInfoJson);
#endif
#if DEBUG
        Debug.LogFormat("SaveUserInfo {0}\n{1}", profileID, uInfoJson);
#endif
    }
    public void ClearUserInfo()
    {
        var profileID = ProfileID;
        if (string.IsNullOrEmpty(profileID)) return;

#if ANTICHEAT
        CodeStage.AntiCheat.Storage.ObscuredPrefs.SetString("UserInfo_" + profileID, string.Empty);
#else
        PlayerPrefs.SetString("UserInfo_" + profileID, string.Empty);
#endif
        UInfo = UserInfoUtils.GenerateDefaultUserInfo(profileID);
        GID = 0;
        AccessToken = string.Empty;

        UpdatesResourceLog.Clear();
        SaveUpdateLogs();
    }
    public void LoadUpdateLogsFromPref()
    {
        var profileID = ProfileID;

        string key = string.Format("ULog_{0}_{1}", GID, profileID);
#if ANTICHEAT
        var jsonStr = CodeStage.AntiCheat.Storage.ObscuredPrefs.GetString(key, string.Empty);
#else
        var jsonStr = PlayerPrefs.GetString(key, string.Empty);
#endif
        if (string.IsNullOrEmpty(jsonStr) == false)
        {
            try
            {
                UpdatesResourceLog.AddRange(LitJson.JsonMapper.ToObject<UpdateResourceLog[]>(jsonStr));
            }
            catch
            {
            }
        }
    }
    public void SaveUpdateLogs()
    {
        if (UInfo == null) return;
        if (UInfo.Gamer == null) return;

        var profileID = ProfileID;

        if (string.IsNullOrEmpty(profileID)) return;

        string key = string.Format("ULog_{0}_{1}", GID, profileID);

#if ANTICHEAT
        CodeStage.AntiCheat.Storage.ObscuredPrefs.SetString(key, LitJson.JsonMapper.ToJson(UpdatesResourceLog));
#else
        PlayerPrefs.SetString(key, LitJson.JsonMapper.ToJson(UInfo));
#endif
    }
    public bool IsUserInfoSync()
    {
        var ts = TimeUtils.Now - LastTimeUpdateInfo;
        if (ts.TotalMinutes > 3 || UpdatesResourceLog.Count > 0)
        {
            return false;
        }
        return true;
    }
    public void OnUpdateFailedLogin(UserInfoResponse response)
    {
        if (response != null && response.UInfo != null && response.UInfo.Gamer != null)
        {
            AccessToken = response.UInfo.Gamer.Token;
            GID = response.UInfo.GID;
        }
    }
    public void OnLoginFinished(UserInfoResponse response)
    {
        IsLogon = true;

        SaveUpdateLogs();
        UpdatesResourceLog.Clear();

        if (response != null && response.UInfo != null)
        {
            AccessToken = response.UInfo.Gamer.Token;
            GID = response.UInfo.GID;
            UpdateUserInfo(response.UInfo, true);
        }
        else
        {
            if (UInfo == null || UInfo.Gamer == null)
            {
                LoadUserInfoFromPref(ProfileID);
            }

            if (UInfo != null)
            {
                GID = UInfo.GID;
                if (UInfo.Gamer != null)
                {
                    AccessToken = UInfo.Gamer.Token;
                }
            }
        }

        LoadUpdateLogsFromPref();

        UpdateTimeMaterial();
    }
    private void OnEnable()
    {
        UInfo = new UserInfo();
    }
    private void Start()
    {
        if (OfflineMode)
        { 
            //hungnv _ = ConfigManager.LoadConfigs_Client();
        }
        else
        {
            //hungnv Hiker.GUI.GUIManager.Instance.SetScreen("Loading");
        }
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
    }
    public void UpdateUserInfo(UserInfo other, bool isNetworkInfo, bool needCheckReward = true)
    {
        if (other != null)
        {
            GameClient.Instance.ServerTimeDiffTick = other.ServerTimeTick - TimeUtils.Now.Ticks;
            if (isNetworkInfo)
            {
                LastTimeUpdateInfo = TimeUtils.Now;
            }
        }

        UInfo.Update(other);

        if (isNetworkInfo)
        {
            if (UInfo.GID != other.GID && other.GID > 0)
            {
                UInfo.GID = other.GID;
            }
        }

        if (UInfo.GID > 0 && UInfo.GID != GID)
        {
            GID = UInfo.GID;
        }
        if (GID > 0 && UInfo.GID == GID && UInfo.Gamer != null && AccessToken != UInfo.Gamer.Token)
        {
            AccessToken = UInfo.Gamer.Token;
        }

        listRewards = UInfo.Rewards;

        OnUpdateUserInfo(needCheckReward);
        //UINotification.UpdateData();
    }
    public bool CheckRewardInfo(bool needShowPopupDisplay = true)
    {
        if (listRewards.Count > 0)
        {
            return true;
        }

        return false;
    }
    string chestName;
    List<GeneralReward> listRewards = new List<GeneralReward>();
    public void OnUpdateUserInfo(bool needDisplayReward = true)
    {
        var networkData = NetworkDataSync.ListNetworkData.ToArray();
        for (int i = networkData.Length - 1; i >= 0; --i)
        {
            var g = networkData[i];
            if (g != null)
            {
                g.SyncNetworkData();
            }
        }

        if (GameScreenManager.CurrentScreenType == ScreenType.ScreenHome || GameScreenManager.CurrentScreenType == ScreenType.ScreenPlay)
        {
            CheckRewardInfo(needDisplayReward);
        }
    }
    public static bool CompareHashListMd5(string oldHash, string newHash)
    {
        if (oldHash == newHash) return true;
        if (string.IsNullOrEmpty(oldHash)) return false;
        if (string.IsNullOrEmpty(newHash)) return true;

        var list1 = LitJson.JsonMapper.ToObject<List<string>>(oldHash);
        var list2 = LitJson.JsonMapper.ToObject<List<string>>(newHash);
        if (list1.Count < list2.Count) return false; // if new hash have more offer item

        foreach (var p2 in list2)
        {
            if (list1.Contains(p2) == false) return false; // have one item is new
        }
        return true;
    }
    void LogOut()
    {
        SaveUpdateLogs();
        UpdatesResourceLog.Clear();

        if (UInfo != null)
        {
            SaveUserInfo();
        }
        UInfo = null;
        IsLogon = false;
    }
    IEnumerator CoRestartGame()
    {
        //hungnv PopupNetworkLoading.Create(Localization.Get("RestartGame"));
        GamePopupManager.CloseAll();
        GameScreenManager.CloseAll();
        LogOut();
        //hungnv ConfigManager.loaded = false;
        //hungnv Hiker.GUI.GUIManager.Instance.SetScreen("Loading");

        yield return null;
    }
    public void RestartGame()
    {
        StartCoroutine(CoRestartGame());
    }
    public void ShowGameVersionUpdadePopup(string url)
    {
        //client need upgrade
        PopupConfirm.Create(Localization.Get("client_upgrade_notify_desc"), () =>
         {
             Debug.Log(url);
             Application.OpenURL(url);
         }, false, "", Localization.Get("client_upgrade_notify_title"));
    }
    public void ShowConfigVersionUpdatePopup()
    {
        //client need upgrade
        PopupConfirm.Create(Localization.Get("config_upgrade_notify_desc"), () =>
        {
            RestartGame();
        }, false, string.Empty, Localization.Get("config_upgrade_notify_title"));
    }
    public void ShowPopupMessageAndQuit(string msg)
    {
        //client need upgrade
        PopupConfirm.Create(msg, () =>
        {
            Application.Quit();
        });
    }
    
    public void RequestAssetBundlesInfo(System.Action<string> onSuccess, System.Action<ERROR_CODE> onFail)
    {

    }

    float intervalUpdateTheLucUnlimit = 0;
    float intervalUpdateNoAds = 0;

    private void Update()
    {
        if (intervalUpdateNoAds <= 0f)
        {
            intervalUpdateNoAds = 30f;

            CheckUpdateNoAds();
        }
        else
        {
            intervalUpdateNoAds -= Time.unscaledDeltaTime;
        }

        if (intervalUpdateTheLucUnlimit <= 0f)
        {
            intervalUpdateTheLucUnlimit = 1f;
            CheckUpdateUnlimitedTheLuc();
        }
        else
        {
            intervalUpdateTheLucUnlimit -= Time.unscaledDeltaTime;
        }
    }

    public void UpdateTimeMaterial()
    {
        CheckUpdateNoAds();
        CheckUpdateUnlimitedTheLuc();

        //CheckUpdateVIP();
        //CheckUpdateTenLua();
        //CheckUpdateDongHo();
    }
    void CheckUpdateNoAds()
    {
        
    }
    public void CheckUpdateUnlimitedTheLuc()
    {
        
    }
    public static void Init()
    {
        Instance.GetGameData();
    }
    private void GetGameData()
    {
        string dataJSON = "";
        if (UInfo.CustomData != null && UInfo.CustomData.Contains("ThatMaySeat_Data"))
        {
            dataJSON = UInfo.CustomData["ThatMaySeat_Data"].ToString();
            ThatMySeatData = JsonMapper.ToObject<ThatMySeatData>(dataJSON);
        }
        else
        {
            if (UInfo.CustomData == null)
                UInfo.CustomData = new JsonData();
            // khoi tao data
            ThatMySeatData = new ThatMySeatData();
            ThatMySeatData.InitNew();
            UInfo.CustomData["ThatMaySeat_Data"] = new JsonData();
            UInfo.CustomData["ThatMaySeat_Data"].SetJsonType(JsonType.Object);
            UInfo.CustomData["ThatMaySeat_Data"] = JsonMapper.ToJson(ThatMySeatData);
            SaveUserInfo();
        }
    }
    public void EndGame(bool win, GameMode mode)
    {
        if (mode == GameMode.Campaign)
        {
            if (win)
            {
                CompleteCampaign();
            }
            else
            {
                ResetExtraLifeEvent();
            }
            UpdateTreasureClimbData(win);
        }
        else if (mode == GameMode.Story)
        {
            if (win)
            {
                CompleteShortStory();
            }
        }
    }
    private void UpdateTreasureClimbData(bool win)
    {
        var treasureClimbData = UInfo.GetTreasureClimbData();
        if (treasureClimbData != null)
        {
            var maxLevel = ConfigManager.OtherConfig.TreasureLevel;
            if (treasureClimbData.Level < maxLevel
                && treasureClimbData.JoinTime > TimeUtils.Now.AddDays(-1)
                && treasureClimbData.PlayerCount > 0)
            {
                if (win)
                {
                    treasureClimbData.Level++;
                    var min = ConfigManager.OtherConfig.TreasureMinPlayer;
                    var half = (float)(treasureClimbData.PlayerCount - min) / 2f + min;
                    var newCount = (int)(UnityEngine.Random.Range(half, treasureClimbData.PlayerCount));
                    treasureClimbData.PlayerCount = newCount;
                    //PopupTreasureClimb.Create();
                }
                else
                {
                    treasureClimbData.PlayerCount = 0;
                    //PopupTreasureClimb.Create();
                }
                UInfo.UpdateTreasureClimbData(treasureClimbData);
                OnUpdateUserInfo();
            }
        }
    }
    private void ResetExtraLifeEvent()
    {
        GameClient.Instance.UInfo.SaveLevelExtraLife(0);
    }
    private void CompleteCampaign()
    {
        UInfo.Progress.CurLevel += 1;
        // update level extra life
        if (UInfo.HasJoinExtraLife())
        {
            int levelExtraLife = UInfo.GetLevelExtraLife();
            levelExtraLife += 1;
            UInfo.SaveLevelExtraLife(levelExtraLife);
        }
        OnUpdateUserInfo();
    }
    public bool ShouldClaimGoldStory()
    {
        return false;
    }
    private void CompleteShortStory()
    {
    }
    public void UnlockStoryByGold(string storyName, Action refreshCallback)
    {
    }
    public void RefreshUISyncData()
    {
        //UIRefreshSyncData.Refresh();
    }
    public void SetVibration(bool f)
    {
        ThatMySeatData.SettingData.Vibrate = f;
    }
    public void SetSoundVolume(float v)
    {
        ThatMySeatData.SettingData.SoundVolume = v;
    }
    public void SetMusicVolume(float v)
    {
        ThatMySeatData.SettingData.MusicVolume = v;
    }
    public static bool Sound
    {
        get
        {
            return Instance.ThatMySeatData.SettingData.Sound;
        }
    }
    public static bool Music
    {
        get
        {
            return Instance.ThatMySeatData.SettingData.Music;
        }
    }
    public static bool UnlockHome()
    {
        return Instance.UInfo.Progress.CurLevel >= ConfigManager.OtherConfig.HomeLevelRequire;
    }
    public static void UpdateCooldownShowInterAdsByRewardedAd()
    {
        Instance.ThatMySeatData.IntersAdsDisplayLastTime = DateTime.Now + TimeSpan.FromSeconds(ConfigManager.OtherConfig.IntersAdsCooldown * 0.5f);
    }
    public static bool CheckIntersAdsCooldown()
    {
        if (DateTime.Now >= Instance.ThatMySeatData.IntersAdsDisplayLastTime)
        {
            Instance.ThatMySeatData.IntersAdsDisplayLastTime = DateTime.Now + TimeSpan.FromSeconds(ConfigManager.OtherConfig.IntersAdsCooldown);
            return true;
        }
        return false;
    }
    public static bool CheckAppOpenAdsCooldown()
    {
        if (DateTime.Now >= Instance.ThatMySeatData.AppOpenAdsDisplayLastTime)
        {
            Instance.ThatMySeatData.AppOpenAdsDisplayLastTime = DateTime.Now + TimeSpan.FromSeconds(ConfigManager.OtherConfig.AppOpenAdsCooldown);
            return true;
        }
        return false;
    }
    public static void UpdateCooldownShowAppOpenAd()
    {
        Instance.ThatMySeatData.AppOpenAdsDisplayLastTime = DateTime.Now + TimeSpan.FromSeconds(ConfigManager.OtherConfig.AppOpenAdsCooldown);
    }

    public void ClaimTreasureClimb()
    {
        var data = UInfo.GetTreasureClimbData();
        if (data != null)
        {
            if (data.JoinTime > TimeUtils.Now.AddDays(-1) && data.PlayerCount > 0)
            {
                var maxLevel = ConfigManager.OtherConfig.TreasureLevel;
                if (data.Level == maxLevel)
                {
                    data.Level++;
                    var maxGold = ConfigManager.OtherConfig.TreasureGold;
                    var gold = (int)((float)maxGold / (float)data.PlayerCount); 
                    GeneralReward reward = new GeneralReward();
                    reward.AddGold(gold);
                    UInfo.TraThuong(reward, "ClaimTreasurClimb");
                    UInfo.UpdateTreasureClimbData(data);
                    OnUpdateUserInfo();
                }
            }
        }
    }
}
public class ThatMySeatData
{
    public SettingData SettingData;
    public DateTime IntersAdsDisplayLastTime;
    public DateTime AppOpenAdsDisplayLastTime;
    public void InitNew()
    {
        SettingData = new SettingData();
        SettingData.Sound = true;
        SettingData.Music = true;
        SettingData.SoundVolume = 1;
        SettingData.MusicVolume = -11;
        SettingData.Vibrate = true;
        IntersAdsDisplayLastTime = default;
        AppOpenAdsDisplayLastTime = default;
    }
}
public class SettingData
{
    public int LanguageID;
    public bool Sound;
    public bool Music;
    public float SoundVolume;
    public float MusicVolume;
    public bool Vibrate;
}