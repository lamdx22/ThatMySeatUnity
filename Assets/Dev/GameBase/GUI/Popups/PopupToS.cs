using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Hiker.GUI
{
    using UnityEngine.UI;

    public class PopupToS : GamePopupBase
    {
        public GameObject grpTos;
        public GameObject grpDetail;

        public static PopupToS instance;

        public static void Create()
        {
            if (instance == null)
            {
                instance = GamePopupManager.Create<PopupToS>("PopupToS");
            }
            instance.grpTos.SetActive(true);
            instance.grpDetail.SetActive(false);
        }

        public static int GetTOSPref()
        {
            return PlayerPrefs.GetInt("TOS", 0);
        }

        [UIDelegate]
        public override void OnClose()
        {
            PlayerPrefs.SetInt("TOS", 1);

            //Hungnv AnalyticsManager.LogEvent("AGREE_TOS");
#if UNITY_IOS
            //if (PopupAppTracking.NeedRequirePermisionTracking())
            //{
            //    var haveATT = PopupAppTracking.GetAppTrackingTransparencySetting();
            
            //    //PopupMessage.Create(MessagePopupType.TEXT, "ATT " + haveATT);
                
            //    if (haveATT == 0)
            //    {
            //        PopupAppTracking.Create();
            //    }
            //    else
            //    {
            //        GameClient.instance.LoginToServer();
            //    }
            //}
            //else
#endif
            {
                //GameClient.instance.LoginToServer();
                //if (Hiker.GUI.Shootero.ScreenLoading.Instance && Hiker.GUI.Shootero.ScreenLoading.Instance.gameObject.activeSelf)
                //{
                //    Hiker.GUI.Shootero.ScreenLoading.Instance.LoginToServer();
                //}
            }

            base.OnClose();
        }

        [UIDelegate]
        public void OnBack()
        {
            if (grpDetail.gameObject.activeSelf)
            {
                grpTos.SetActive(true);
                grpDetail.SetActive(false);
            }
            else
            {
                base.OnClose();
            }
        }

        [UIDelegate]
        public void OnDetailClick()
        {
            //Dismiss();
            //Hungnv AnalyticsManager.LogEvent("DETAIL_TOS");
            //PopupTermOfServicesReadMore.Create();
            grpTos.SetActive(false);
            grpDetail.SetActive(true);
        }

        [UIDelegate]
        public void OnTOSClick()
        {
            Application.OpenURL(Localization.Get("TOS_url_tos"));
        }

        [UIDelegate]
        public void OnPolicyClick()
        {
            Application.OpenURL(Localization.Get("TOS_url_policy"));
        }
    }
}