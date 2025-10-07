using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Hiker.Networks
{
    using Cysharp.Threading.Tasks;
    using Hiker.GUI;
    using Hiker.Networks.Data;
    using LitJson;
    using System.Globalization;

    public partial class ServerLayer : MonoBehaviour
    {
        public void LoginDevice(string deviceID, bool ignoreErr, System.Action<bool> onFinished)
        {
            var req = new LoginRequest
            {
                DeviceID = deviceID,
                LoginType = (int)LoginType.DEVICE,
                props = UserInfo.ALL_PROPS,
            };

            var UInfo = GameClient.Instance.UInfo;
            if (UInfo == null || UInfo.Gamer == null)
            {
                GameClient.Instance.LoadUserInfoFromPref(deviceID);
                GameClient.Instance.UpdateTimeMaterial();

                UInfo = GameClient.Instance.UInfo;
                if (UInfo != null)
                {
                    var display = UInfo.Display;
                    if (display == null)
                    {
                        string na = CultureInfo.CurrentUICulture.Name.Substring(3, 2);
                        UInfo.Display = display = new UserDisplay
                        {
                            GID = UInfo.GID,
                            NA = string.IsNullOrEmpty(na) ? "World" : na,
                            Name = string.Empty,
                            Progress = 0,
                        };
                    }

                    if (string.IsNullOrWhiteSpace(display.Ava))
                    {
                        display.Ava = ConfigManager.GetDefaultAvatar();
                    }
                    if (string.IsNullOrWhiteSpace(display.Fra))
                    {
                        display.Fra = ConfigManager.GetDefaultFrame();
                    }
                }
            }

            req.UpdateGIDData();

            PlayerPrefs.SetInt("LoginType", (int)req.LoginType);
            // wont save userInfo in last login data
            PlayerPrefs.SetString("LoginDatas", LitJson.JsonMapper.ToJson(req));

            req.UInfo = new UserInfo();
            req.UInfo.Update(GameClient.Instance.UInfo);

            req.UInfo.ListMails = null;
            req.UInfo.ListOffers = null;
            //req.UInfo.topNation = null;

            this.client.SendRequest("RequestLogin", LitJson.JsonMapper.ToJson(req),
                (data) =>
                {
                    var loginResponse = JsonMapper.ToObject<LoginResponse>(data);
                    if (ValidateResponse(loginResponse))
                    {
                        GameClient.Instance.DeviceID = deviceID;
                        GameClient.Instance.SocialID = string.Empty;
                        GameClient.Instance.OnLoginFinished(loginResponse);
                    }
                    onFinished?.Invoke(true);
                },
                showLoading: false,
                ignoreError: ignoreErr,
                (isNetworkErr, err) =>
                {
                    GameClient.Instance.DeviceID = deviceID;
                    GameClient.Instance.SocialID = string.Empty;
                    GameClient.Instance.OnLoginFinished(null);
                    onFinished?.Invoke(false);
                }, timeOut: 30);

            UniTask.Void(async () =>
            {
                await UniTask.Delay(10000, true);
                onFinished?.Invoke(false);
            });
        }

        public void LoginSocial(string socialID, string deviceID, string socialName, bool ignoreErr, System.Action<bool> onFinished)
        {
            var req = new LoginRequest
            {
                DeviceID = deviceID,
                SocialID = socialID,
                Datas = new string[]
                {
                    socialName
                },
                props = UserInfo.ALL_PROPS,
#if UNITY_ANDROID
                LoginType = (int)LoginType.GOOGLE,
#elif UNITY_IOS
                LoginType = (int)LoginType.APPLE,
#endif
            };

            var UInfo = GameClient.Instance.UInfo;
            if (UInfo == null || UInfo.Gamer == null)
            {
                GameClient.Instance.LoadUserInfoFromPref(string.IsNullOrEmpty(socialID) ? deviceID : socialID);
                GameClient.Instance.UpdateTimeMaterial();

                UInfo = GameClient.Instance.UInfo;
                if (UInfo != null)
                {
                    var display = UInfo.Display;
                    if (display == null)
                    {
                        string na = CultureInfo.CurrentUICulture.Name.Substring(3, 2);
                        UInfo.Display = display = new UserDisplay
                        {
                            GID = UInfo.GID,
                            NA = string.IsNullOrEmpty(na) ? "World" : na,
                            Name = string.Empty,
                            Progress = 0,
                        };
                    }

                    if (string.IsNullOrWhiteSpace(display.Ava))
                    {
                        display.Ava = ConfigManager.GetDefaultAvatar();
                    }
                    if (string.IsNullOrWhiteSpace(display.Fra))
                    {
                        display.Fra = ConfigManager.GetDefaultFrame();
                    }
                }
            }

            req.UpdateGIDData();

            PlayerPrefs.SetInt("LoginType", (int)req.LoginType);
            // wont save userInfo in last login data
            PlayerPrefs.SetString("LoginDatas", LitJson.JsonMapper.ToJson(req));

            req.UInfo = new UserInfo();
            req.UInfo.Update(GameClient.Instance.UInfo);

            req.UInfo.ListMails = null;
            req.UInfo.ListOffers = null;
            //req.UInfo.topNation = null;

            this.client.SendRequest("RequestLogin", LitJson.JsonMapper.ToJson(req),
                (data) =>
                {
                    var loginResponse = JsonMapper.ToObject<LoginResponse>(data);
                    if (ValidateResponse(loginResponse))
                    {
                        GameClient.Instance.DeviceID = deviceID;
                        GameClient.Instance.SocialID = socialID;
                        GameClient.Instance.OnLoginFinished(loginResponse);
                    }
                    onFinished?.Invoke(true);
                },
                showLoading: false,
                ignoreError: ignoreErr,
                (isNetworkErr, err) =>
                {
                    GameClient.Instance.DeviceID = deviceID;
                    GameClient.Instance.SocialID = socialID;

                    GameClient.Instance.OnLoginFinished(null);
                    onFinished?.Invoke(false);
                }, timeOut: 30);

            UniTask.Void(async () =>
            {
                await UniTask.Delay(10000, true);
                onFinished?.Invoke(false);
            });
        }

        public void RequestGetUserInfo(string[] props, bool runInBackground)
        {
            var req = new GetUserInfoRequest();
            req.UpdateGIDData();
            req.Props = props;

            this.client.SendRequest("RequestGetUserInfo", LitJson.JsonMapper.ToJson(req),
                (data) =>
                {
                    var response = JsonMapper.ToObject<LoginResponse>(data);
                    if (ValidateResponse(response))
                    {
                        GameClient.Instance.UpdateUserInfo(response.UInfo, true);
                    }
                },
                showLoading: runInBackground == false,
                ignoreError: runInBackground,
                (isNetworkErr, err) =>
                {
                });
        }

        bool isUpdatingResource = false;

        public void RequestUpdateResource(System.Action<bool> onFinish, bool isBackground, bool ignoreErr)
        {
            if (isUpdatingResource)
            {
                onFinish?.Invoke(false);
                return;
            }

            var req = new UpdateResourceRequest();
            req.UpdateGIDData();
            req.DeviceID = GameClient.Instance.DeviceID;
            req.SocialID = GameClient.Instance.SocialID;

            req.UInfo = new UserInfo();
            req.UInfo.Update(GameClient.Instance.UInfo);
            req.UInfo.ListMails = null;
            req.UInfo.ListOffers = null;
            //req.UInfo.topNation = null;

            req.Updates = GameClient.Instance.UpdatesResourceLog.ToArray();
            req.props = UserInfo.ALL_PROPS;
            if (string.IsNullOrEmpty(req.token))
            {
                req.token = GameClient.Instance.UInfo.Gamer.Token;
            }
            isUpdatingResource = true;

            var reqStr = LitJson.JsonMapper.ToJson(req);

            this.client.SendRequest("RequestUpdateResource", reqStr,
                (data) =>
                {
                    try
                    {
                        var response = JsonMapper.ToObject<UpdateResourceResponse>(data);
                        if (ValidateResponse(response))
                        {
                            if (string.IsNullOrEmpty(GameClient.Instance.AccessToken))
                            {
                                GameClient.Instance.OnUpdateFailedLogin(response);
                            }
                            else
                            {
                                GameClient.Instance.UpdateUserInfo(response.UInfo, true, false);
                                GameClient.Instance.UpdatesResourceLog.Clear();
                            }
                        }

                        onFinish?.Invoke(true);
                    }
                    finally
                    {
                        isUpdatingResource = false;
                    }
                },
                showLoading: isBackground == false,
                ignoreError: ignoreErr,
                (isNetworkErr, err) =>
                {
                    try
                    {
                        onFinish?.Invoke(false);
                    }
                    finally
                    {
                        isUpdatingResource = false;
                    }
                });
        }

        public void RequestClearGamerData(System.Action<bool> onFinish)
        {
            var req = new GIDRequest();
            req.UpdateGIDData();
            if (string.IsNullOrEmpty(req.token))
            {
                req.token = GameClient.Instance.UInfo.Gamer.Token;
            }
            this.client.SendRequest("RequestClearGamerData", LitJson.JsonMapper.ToJson(req),
                (data) =>
                {
                    try
                    {
                        onFinish?.Invoke(true);
                    }
                    finally
                    {
                    }
                },
                showLoading: true,
                ignoreError: false,
                (isNetworkErr, err) =>
                {
                    onFinish?.Invoke(false);
                });
        }
    }
}