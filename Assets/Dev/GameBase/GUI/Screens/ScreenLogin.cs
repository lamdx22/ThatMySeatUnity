using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Hiker.GUI.Shootero
{
    using Cysharp.Threading.Tasks;
    using TMPro;
    using UnityEngine.UI;

    public class ScreenLogin : ScreenBase
    {
        public TMP_InputField deviceID;

        string deviceIDVal = string.Empty;

        public override void OnActive()
        {
            if (ResourceBar.instance)
            {
                ResourceBar.instance.gameObject.SetActive(false);
            }

            string id = PlayerPrefs.GetString("DeviceID", string.Empty);
            if (string.IsNullOrEmpty(id) == false)
            {
                this.deviceID.text = id;
            }
            base.OnActive();
        }
        [UIDelegate]
        public void OnBtnLoginClick()
        {
            var curVal = deviceID.text;
            curVal = curVal.Trim();
            deviceIDVal = curVal;
            if (string.IsNullOrEmpty(curVal) == false)
            {
                GameClient.Instance.srvLayer.LoginDevice(curVal, true, OnLoginSuccess);
            }
        }

        void OnLoginSuccess(bool re)
        {
            if (re)
            {
                GameClient.Instance.DeviceID = deviceIDVal;

                PlayerPrefs.SetString("DeviceID", deviceIDVal);
            }
            if (GameScreenManager.CurrentScreenType ==  ScreenType.ScreenLogin || GameScreenManager.CurrentScreenType == ScreenType.ScreenLoading)
            {
                GameScreenManager.OpenScreen(ScreenType.ScreenHome);
            }
            
        }
    }
}