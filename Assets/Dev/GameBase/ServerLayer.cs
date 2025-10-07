using Hiker.Networks;
using Hiker.Networks.Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Hiker.Networks
{
    [RequireComponent(typeof(HTTPClient))]
    public partial class ServerLayer : MonoBehaviour
    {
        public enum TargetServer
        {
            LOCAL,
            PRIVATE_CLOUD,
            AMAZON
        }

        public TargetServer targetServer;


        protected HTTPClient client;

        private void Awake()
        {
            client = GetComponent<HTTPClient>();

            string url = PlayerPrefs.GetString("SERVER_URL");
            if (string.IsNullOrEmpty(url))
            {
#if UNITY_EDITOR
                // no change for target server when play in editor
#elif CHEAT_APK
                targetServer = TargetServer.PRIVATE_CLOUD;
#else
                targetServer = TargetServer.AMAZON;
#endif

                //var versionUrl = "localhost:18133";
                // version 100
                var versionUrl = "hikergameapiserver-env.us-west-2.elasticbeanstalk.com";

                url = "http://" + versionUrl + "/thatmyseat/"; // gamecode = xoanday

                switch (this.targetServer)
                {
                    case TargetServer.LOCAL:
                        url = url.Replace(versionUrl, "localhost:18133");
                        url = url.Replace(@"https://", @"http://");
                        break;
                    case TargetServer.PRIVATE_CLOUD:
                        url = url.Replace(versionUrl, "hikerapiserver-env-test.eba-ni9p47mt.ap-southeast-1.elasticbeanstalk.com");
                        break;
                    default:
                        break;
                }
            }

            OverrideURL(url);
        }

        void OverrideURL(string url)
        {
            if (url.StartsWith("http://") || url.StartsWith("https://"))
            {
                client.OverrideURL(url);
                Hiker.HikerLog.LogDebugOnly(url);
            }
        }

        private void Start()
        {
            //hungnv yield return new WaitUntil(() => ConfigManager.loaded);
//#if DEBUG
//            TestRequest();
//#endif
        }

//#if DEBUG
//        public void TestRequest()
//        {
//            client.SendRequest("PingPong", "duongrs", (data) =>
//            {
//                Debug.Log(data);
//            }, false, true, (isNetworkErr, err) =>
//            {
//                Debug.Log(err);
//            });
//        }
//#endif

        void DisplayerResponseMessage(Hiker.GUI.MessagePopupType msgType, string srvMessage)
        {
#if DEBUG
            Debug.Log(srvMessage);
#endif
            if (srvMessage.StartsWith("[LOCAL]"))
            {
                Hiker.GUI.PopupMessage.Create(Hiker.GUI.MessagePopupType.ERROR,
                    Localization.Get(srvMessage.Substring(7)));
            }
            else
            {
                Hiker.GUI.PopupMessage.Create(Hiker.GUI.MessagePopupType.ERROR, srvMessage);
            }
        }

        bool ValidateResponse(ExDataBase response)
        {
            if (response == null)
            {
                Debug.Log("response is null");
                return false;
            }

            switch (response.ErrorCode)
            {
                case ERROR_CODE.OK:
                    return true;
                case ERROR_CODE.INVALID_REQUEST:
                    //RequestGetUserInfo(UserInfo.ALL_PROPS, true);
                    if (string.IsNullOrEmpty(response.ErrorMessage) == false)
                    {
                        DisplayerResponseMessage(Hiker.GUI.MessagePopupType.TEXT, response.ErrorMessage);
                    }
                    return false;
                case ERROR_CODE.INVALIDATE_ACCESS_TOKEN:
                    Debug.Log("Invalid Access Token");
                    Hiker.GUI.PopupConfirm.Create(Localization.Get("INVALID_ACCESS_TOKEN"),
                        () =>
                        {
                            GameClient.Instance?.RestartGame();
                        },
                        false,
                        Localization.Get("ok"), title:Localization.Get("Notice"));
                    //Hiker.GUI.PopupMessage.Create(Hiker.GUI.MessagePopupType.ERROR,
                    //    Localization.Get("INVALID_ACCESS_TOKEN"));
                    return false;
                case ERROR_CODE.GAME_VERSION_INVALID:
                    GameClient.Instance?.ShowGameVersionUpdadePopup(response.ErrorMessage);
                    return false;
                //case ERROR_CODE.INVALID_INSTALL:
                //    GameClient.instance?.ShowInvalidInstallPopup(response.ErrorMessage);
                //    return false;
                case ERROR_CODE.CONFIG_VERSION_INVALID:
                    GameClient.Instance?.ShowConfigVersionUpdatePopup();
                    return false;
                case ERROR_CODE.DISPLAY_MESSAGE:
                    if (string.IsNullOrEmpty(response.ErrorMessage) == false)
                    {
                        DisplayerResponseMessage(Hiker.GUI.MessagePopupType.TEXT, response.ErrorMessage);
                    }
                    return false;
                case ERROR_CODE.DISPLAY_MESSAGE_AND_QUIT:
                    GameClient.Instance?.ShowPopupMessageAndQuit(response.ErrorMessage);
                    return false;
                case ERROR_CODE.UNKNOW_ERROR:
                    ProcessErrorResponse(response);
                    return false;
                default:
                    return true;
            }
        }

        void ProcessErrorResponse(ExDataBase response)
        {
            if (response == null)
            {
                DisplayerResponseMessage(Hiker.GUI.MessagePopupType.ERROR, "Response is null");
            }
            if (response.ErrorCode != ERROR_CODE.OK)
            {
                if (string.IsNullOrEmpty(response.ErrorMessage) == false)
                {
                    DisplayerResponseMessage(Hiker.GUI.MessagePopupType.ERROR, response.ErrorMessage);
                }
                else
                {
                    DisplayerResponseMessage(Hiker.GUI.MessagePopupType.ERROR,
                        Localization.Get(response.ErrorCode.ToString()));
                }
            }
        }
    }
}