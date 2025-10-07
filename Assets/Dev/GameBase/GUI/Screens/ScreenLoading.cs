using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Unity.Jobs;
using Cysharp.Threading.Tasks;

namespace Hiker.GUI
{
    public class ScreenLoading : ScreenBase
    {
        public TMP_Text lbLoading;
        public TMP_Text lbVersion;

        public Slider loadingSlider;
        private bool isDoneLogoAnim = false;

        public override void OnActive()
        {
            base.OnActive();

            /*Hungnv if (HikerAdsManager.instance)
            {
                HikerAdsManager.instance.HideBanner();
            }*/

            StartCoroutine(CoLoading());
            UpdateVersion();

            /* Hungnv if (HikerAdsManager.instance)
            {
                HikerAdsManager.instance.HideBanner();
            }*/
        }

        void UpdateVersion()
        {
            lbVersion.text = HikerGameVersion.GetGameVersionString()
                //+ "-" + GameClient.instance.GetConfigVersionString()
                ;
        }

        public override void OnDeactive()
        {
            base.OnDeactive();
        }
        IEnumerator CoLoading()
        {
            lbLoading.text = Localization.Get("loading");
            loadingSlider.value = 0f;
            yield return null;
            var tween1 = loadingSlider.DOValue(20, 2f, false);
            //yield return null;
            // load config
            //Hungnv yield return ConfigManager.LoadConfigs_Client().ToCoroutine();
            // preload assets
            //yield return null;
            UpdateVersion();
            var tweener = loadingSlider.DOValue(50, 5f, false);
            //Hungnv yield return new WaitUntil(() => HikerAdsManager.instance != null && HikerAdsManager.instance.DaKhoiTao);
            //Hungnv yield return new WaitUntil(() => isDoneLogoAnim);
            yield return new WaitForSeconds(0.2f);
            LoginToServer();
        }

        string deviceIDVal = string.Empty;
        private void LoginToServer()
        {
#if IRON_SOURCE
        if (IronSourceAdsManager.instance)
            IronSourceAdsManager.instance.InitIronSource();
#endif
            StartLogin();
        }
        private void StartLogin()
        {
            var tweener = loadingSlider.DOValue(100f, 11f, false);

#if UNITY_EDITOR || CHEAT_APK
            GameScreenManager.OpenScreen(ScreenType.ScreenLogin);
#elif SOCIAL_LOGIN
#if UNITY_ANDROID
            lbLoading.text = Localization.Get("LoginGoogle");
#elif UNITY_IOS
            lbLoading.text = Localization.Get("LoginIOS");
#endif
            SocialManager.Instance.DoLogin();
#else
#if UNITY_ANDROID || UNITY_IOS
            deviceIDVal = SystemInfo.deviceUniqueIdentifier;
            GameClient.Instance.srvLayer.LoginDevice(deviceIDVal, true, OnLoginSuccess);
#else
            GUIManager.Instance?.SetScreen("Login");
#endif
#endif
        }

        void OnLoginSuccess(bool re)
        {
            if (re)
            {
                GameClient.Instance.DeviceID = deviceIDVal;

                PlayerPrefs.SetString("DeviceID", deviceIDVal);
            }

            if (GameScreenManager.CurrentScreenType == ScreenType.ScreenLogin || GameScreenManager.CurrentScreenType == ScreenType.ScreenLoading)
            {
                GameScreenManager.OpenScreen(ScreenType.ScreenHome);
            }
        }

        public void OnDoneLogoAnim()
        {
            isDoneLogoAnim = true;
        }
    }
}
