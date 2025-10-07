using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Hiker.GUI
{
    using UnityEngine.UI;
    using Hiker.Networks.Data;
    //Hungnv using Hiker.Util;
    using DateTime = System.DateTime;
    using static Hiker.GUI.ResourceBar;

    public class ScreenMain : ScreenBase
    {
        public static ScreenMain instance;

        private ResourceBar resourceBar;
        public ResourceType[] resourceMask;

        private void Awake()
        {
            instance = this;
        }
        [UIDelegate]
        public bool OnBack()
        {
            if (IsShowingMainPage() == false)
            {
                GoToPanel(1);
                return true;
            }
            else
            {
                PopupConfirm.Create(Localization.Get("quit_confirm_msg"), () =>
                {
                    Application.Quit();
                }, true, Localization.Get("quit"), Localization.Get("quit_confirm_title"));

                return true;
            }
        }

        public void SyncNetworkData()
        {

        }

        [UIDelegate]
        public void OnToggleShop()
        {

        }

        void CheckRewardInfo()
        {
            if (GameClient.Instance && GameClient.Instance.UInfo != null && GameClient.Instance.UInfo.GID > 0)
            {
                GameClient.Instance.CheckRewardInfo();
            }
        }

        public override void OnActive()
        {
            base.OnActive();

#if CHEAT_APK || UNITY_EDITOR
#else
            //string firstLoginKey = "first_login_" + GameClient.instance.ProfileID;
            //if (PlayerPrefs.GetInt(firstLoginKey, 0) == 0)
            //{
            //    AnalyticsManager.LogEvent("first_login");
            //    PlayerPrefs.SetInt(firstLoginKey, 1);
            //}
#endif
            CheckRewardInfo();

            if (ResourceBar.instance)
            {
                ResourceBar.instance.gameObject.SetActive(true);
            }

            //Hungnv SoundManager.instance.StartMainMusic();

            SyncNetworkData();

            CheckUpdateUserInfo(true, 900);

            CheckShowOffer();

            var uInfo = GameClient.Instance.UInfo;
            int curPro = 0;
            if (uInfo.Progress != null)
            {
                curPro = uInfo.Progress.CurLevel;
            }

            AddAllToggleListener();
            CheckLockTinhNang();
        }

        public void OnInitializedShop()
        {

        }

        public void CheckLockTinhNang()
        {
            var uInfo = GameClient.Instance.UInfo;
        }

        public bool IsPanelLocked(int panelIdx)
        {
            //return PanelUnlockStatus[panelIdx] == false;
            return false;
        }

        private void RemoveAllToggleListener()
        {
            //for (int i = 0; i < Toggles.Length; ++i)
            //{
            //    if (Toggles[i] != null)
            //    {
            //        if (i == 0) Toggles[i].onValueChanged.RemoveListener(OnToggle0);
            //        if (i == 1) Toggles[i].onValueChanged.RemoveListener(OnToggle1);
            //        if (i == 2) Toggles[i].onValueChanged.RemoveListener(OnToggle2);
            //    }
            //}
        }

        private void AddAllToggleListener()
        {
            //for (int i = 0; i < Toggles.Length; ++i)
            //{
            //    if (Toggles[i] != null)
            //    {
            //        if (i == 0) Toggles[i].onValueChanged.AddListener(OnToggle0);
            //        if (i == 1) Toggles[i].onValueChanged.AddListener(OnToggle1);
            //        if (i == 2) Toggles[i].onValueChanged.AddListener(OnToggle2);
            //    }
            //}
        }

        private void OnToggle0(bool re)
        {
            GoToPanel(0);
        }
        private void OnToggle1(bool re)
        {
            GoToPanel(1);
        }
        private void OnToggle2(bool re)
        {
            GoToPanel(2);
        }

        public void GoToPanel(int panelNumber)
        {
        }

        public void OnPanelChanged()
        {
            //if (CenteredPanel == 0)// panel Shop
            //{
            //    groupShop.OnShowGroup();
            //}
            //else
            //if (CenteredPanel == 1)// panel Home
            //{
            //    //petGroup.OnShowGroup();
            //}
            //else
            //if (CenteredPanel == 2)// panel Social
            //{
            //    //petGroup.DoneChoosingSlot();
            //}

            //if (resourceBar == null) resourceBar = ResourceBar.instance;
            //if (resourceBar != null) resourceBar.ShowMask(resourceMask[CenteredPanel]);
        }

        bool IsShowingMainPage()
        {
            //return CenteredPanel == 1;
            return true;
        }

        DateTime lastTimeCheckOffer = DateTime.MinValue;
        void CheckShowOffer()
        {
            var now = DateTime.Now;
            if ((now - lastTimeCheckOffer).TotalSeconds < 180)
            {
                return;
            }
#if IAP_BUILD
#if UNITY_ANDROID || UNITY_IOS
            if (UnityIAPManager.instance && (UnityIAPManager.instance.IsInited == false || UnityIAPManager.instance.IsInitialized() == false))
            {
                return;
            }
#endif
#endif
            if (GameClient.Instance == null || GameClient.Instance.UInfo == null)
            {
                return;
            }
        }

        public bool IsShouldShowBanner()
        {
            var uInfo = GameClient.Instance.UInfo;
            if (uInfo == null || uInfo.GID == 0) return true;

            if (uInfo.IsNoAdsToDay())
            {
                return false;
            }

            return true;
        }

        void CheckUpdateUserInfo(bool runInBackground, int expireTimeInSeconds = 60 * 3)
        {
            var t = System.TimeZoneInfo.Local.BaseUtcOffset.Hours;
            bool changedTimeZone = false;
            if (PlayerPrefs.GetInt("LastTimeZone", 72) != t)
            {
                PlayerPrefs.SetInt("LastTimeZone", t);
                changedTimeZone = true;
            }

            //var ts = TimeUtils.Now - GameClient.instance.LastTimeUpdateInfo;

            //if (ts.TotalSeconds > expireTimeInSeconds || changedTimeZone)
            if (GameClient.Instance.IsUserInfoSync() == false || changedTimeZone)
            {
                if (Application.internetReachability != NetworkReachability.NotReachable)
                {
                    GameClient.Instance.srvLayer.RequestUpdateResource(null, runInBackground, runInBackground);
                }
            }
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause == false)
            {
                CheckUpdateUserInfo(true, 900);
            }
        }

        public override void OnDeactive()
        {
            base.OnDeactive();
        }
    }
}