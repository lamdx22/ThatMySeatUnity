using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Hiker.GUI
{
    using System;
    using TMPro;
    using UnityEngine.UI;

    public class ResourceBar : NetworkDataSync
    {
        public ResourceDisplay goldDisplay;
        public ResourceDisplay theLucDisplay;
        public UserDisplayItem userDisplayItem;
        
        public GameObject theLucUnlimited;
        public TMP_Text lbTheLucUnlimitTime;

        public TMP_Text lbTheLucRemainTime;

        public GameObject grpGoldTicket;
        public GameObject grpTheLuc;
        public GameObject grpUser;
        public GameObject grpSettingBtn;
        public static ResourceBar instance;
        public List<UIFeatureButton> featureButtons;
        public GameObject bg;

        [Flags]
        public enum ResourceType
        {
            GOLD = 0x1,
            THELUC = 0x2,
            //ADTICKET = 0x4,
            USER = 0x8,
            SETTING = 0x10,
            ALL = -1,
        };

        public ResourceType showingMask = ResourceType.ALL;

        private long curGold = 0;
        private int curTheLuc = 0;

        private void Awake()
        {
            
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            instance = this;
            SyncNetworkData();

            ShowMask(showingMask);
        }
        public void StopUpdateTheLuc(float t)
        {
            interval += t;
        }

        float interval = 0.5f;
        private void Update()
        {
            if (GameClient.Instance == null) return;

            var uInfo = GameClient.Instance.UInfo;
            if (uInfo == null || uInfo.Gamer == null) return;

            if (interval <= 0)
            {
                UpdateTheLuc();
                interval = 0.5f;
            }
            else
            {
                interval -= Time.unscaledDeltaTime;
            }
        }

        public void ShowMask(ResourceType mask)
        {
            if (grpTheLuc)
                grpTheLuc.SetActive((mask & ResourceType.THELUC) != 0);
            if (grpGoldTicket)
                grpGoldTicket.SetActive((mask & ResourceType.GOLD) != 0);
            if (grpSettingBtn)
                grpSettingBtn.SetActive((mask & ResourceType.SETTING) != 0);
            if (grpUser)
                grpUser.SetActive((mask & ResourceType.USER) != 0);

            showingMask = mask;
        }

        void UpdateTheLuc()
        {
            var uInfo = GameClient.Instance.UInfo;
            if (uInfo == null || uInfo.Gamer == null) return;

            if (theLucUnlimited != null)
            {
                var thelucUnlimit = uInfo.GetCurrentMaterial(GameResource.TheLucUnlimit);
                if (thelucUnlimit != null && thelucUnlimit.Num > 0)
                {
                    theLucUnlimited.gameObject.SetActive(true);
                    theLucDisplay.gameObject.SetActive(false);

                    var timeNow = GameClient.Instance.ServerTime;
                    var endTime = timeNow.AddSeconds(thelucUnlimit.Num);

                    lbTheLucUnlimitTime.text = ConfigManager.GetTimeRemainStringNoDate(timeNow, endTime);
                }
                else
                {
                    theLucUnlimited.gameObject.SetActive(false);
                    theLucDisplay.gameObject.SetActive(true);
                }
            }

            var gttg = uInfo.ListGTTGs.Find(e => e.Name == GameResource.TheLucName);
            if (gttg != null)
            {
                theLucDisplay.UpdateValue(gttg.Val);

                if (gttg.Val >= gttg.MaxVal)
                {
                    lbTheLucRemainTime.text = Localization.Get("full").ToUpper();
                }
                else
                {
                    var cfg = ConfigManager.GetGiaTriThoiGianConfig(gttg.Name);
                    var theLucRegenTime = 3600f / cfg.RegenPerHour;
                    var timeRegen = gttg.LastUpdate.AddSeconds(theLucRegenTime);
                    var timeNow = GameClient.Instance.ServerTime;
                    if (timeRegen < timeNow)
                    {
                        gttg = uInfo.UpdateGTTG(gttg, timeNow);

                        UpdateTheLuc();
                    }
                    else
                    {
                        var ts = timeRegen - timeNow;
                        lbTheLucRemainTime.text = string.Format("{0:00}:{1:00}", ts.Minutes, ts.Seconds);
                    }
                }
            }
            else
            {
                if (theLucUnlimited)
                {
                    theLucUnlimited.gameObject.SetActive(false);
                }
            }
        }

        public override void SyncNetworkData()
        {
            if (GameClient.Instance == null) return;

            var uInfo = GameClient.Instance.UInfo;
            if (uInfo == null || uInfo.Gamer == null) return;

            UpdateTheLuc();
            if (goldDisplay)
                goldDisplay.SyncNetworkData();
            DisplayUserInfo();
            featureButtons.ForEach(e => e.CheckUnlock());
        }

        void DisplayUserInfo()
        {
            if (userDisplayItem)
                userDisplayItem.DisplayUserProfile();
        }
        [UIDelegate]
        public void OnBtnAddTheLuc()
        {
            int full = 5;
            var gttg = GameClient.Instance.UInfo.ListGTTGs.Find(e => e.Name == GameResource.TheLucName);
            if (gttg != null && gttg.Val > 0)
            {
                long need = full - gttg.Val;
                if (need > 0)
                {
                }
            }
        }
        [UIDelegate]
        public void OnBtnAddGold()
        {
            
        }
        [UIDelegate]
        public void OnBtnSetting()
        {
        }
        [UIDelegate]
        public void OnUserClick()
        {
        }
    }
}