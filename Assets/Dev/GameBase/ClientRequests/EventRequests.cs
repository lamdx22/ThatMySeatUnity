using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Hiker.Networks
{
    using Hiker.GUI;
    using Hiker.Networks.Data;
    using LitJson;

    public partial class ServerLayer : MonoBehaviour
    {
        public void RequestClaimWinStreak2(int lvl, System.Action<bool, GeneralReward> onFinish)
        {
            if (isUpdatingResource)
            {
                onFinish?.Invoke(false, null);
                return;
            }

            var req = new ClaimWinstreak2Request();
            req.UpdateGIDData();
            req.claimLvl = lvl;
            req.DeviceID = GameClient.Instance.DeviceID;
            req.SocialID = GameClient.Instance.SocialID;
            req.UInfo = GameClient.Instance.UInfo;
            req.Updates = GameClient.Instance.UpdatesResourceLog.ToArray();
            if (string.IsNullOrEmpty(req.token))
            {
                req.token = GameClient.Instance.UInfo.Gamer.Token;
            }
            isUpdatingResource = true;

            var listMails = req.UInfo.ListMails;
            var listOffers = req.UInfo.ListOffers;
            req.UInfo.ListMails = null;
            req.UInfo.ListOffers = null;
            req.props = UserInfo.ALL_PROPS;

            var reqStr = LitJson.JsonMapper.ToJson(req);
            req.UInfo.ListMails = listMails;
            req.UInfo.ListOffers = listOffers;

            this.client.SendRequest("RequestClaimWinStreak2", reqStr,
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
                                GameClient.Instance.UpdateUserInfo(response.UInfo, true, needCheckReward:false);
                                GameClient.Instance.UpdatesResourceLog.Clear();
                                GameClient.Instance.SaveUserInfo();
                            }
                        }

                        GeneralReward allReward = new GeneralReward();
                        if(response.UInfo != null && response.UInfo.Rewards != null && response.UInfo.Rewards.Count > 0)
                        {
                            foreach(var reward in response.UInfo.Rewards)
                            {
                                foreach(var item in reward)
                                {
                                    allReward.AddReward(item.Key, item.Value);
                                }
                            }
                        }

                        onFinish?.Invoke(true, allReward);
                    }
                    finally
                    {
                        isUpdatingResource = false;
                    }
                },
                showLoading: true,
                ignoreError: false,
                (isNetworkErr, err) =>
                {
                    try
                    {
                        onFinish?.Invoke(false, null);
                    }
                    finally
                    {
                        isUpdatingResource = false;
                    }
                });
        }

        public void RequestJoinRushRacing()
        {
            var req = new UpdateResourceRequest();
            req.UpdateGIDData();
            if (string.IsNullOrEmpty(req.token))
            {
                req.token = GameClient.Instance.UInfo.Gamer.Token;
            }
            this.client.SendRequest("RequestJoinRushRacing", LitJson.JsonMapper.ToJson(req),
                (data) =>
                {
                    var response = JsonMapper.ToObject<UpdateResourceResponse>(data);
                    if (ValidateResponse(response))
                    {
                        GameClient.Instance.UpdateUserInfo(response.UInfo, true);

                        //GameClient.UpdateToDayRacing();

                        //if (ScreenBattle.instance && ScreenBattle.instance.gameObject.activeSelf)
                        //{
                        //    ScreenBattle.instance.racingSlider.gameObject.SetActive(true);
                        //    ScreenBattle.instance.racingSlider.SyncNetworkData();
                        //}
                        //hungv AnalyticsManager.LogJoinEventGloryRush();
                    }
                },
                showLoading: true,
                ignoreError: false,
                (isNetworkErr, err) =>
                {
                });
        }

        //public void RequestClaimRushRacing()
        //{
        //    var req = new UpdateResourceRequest();
        //    req.UpdateGIDData();

        //    if (string.IsNullOrEmpty(req.token))
        //    {
        //        req.token = GameClient.Instance.UInfo.Gamer.Token;
        //    }
        //    this.client.SendRequest("RequestClaimRushRacing", LitJson.JsonMapper.ToJson(req),
        //        (data) =>
        //        {
        //            var response = JsonMapper.ToObject<UpdateResourceResponse>(data);
        //            if (ValidateResponse(response))
        //            {
        //                GameClient.Instance.UpdateUserInfo(response.UInfo, true);
        //            }
        //            else
        //            {
        //                if (GameClient.Instance != null && GameClient.Instance.UInfo != null)
        //                {
        //                    GameClient.Instance.UInfo.Racing = null;
        //                    GameClient.Instance.OnUpdateUserInfo();
        //                }
        //            }
        //        },
        //        showLoading: true,
        //        ignoreError: false,
        //        (isNetworkErr, err) =>
        //        {
        //        });
        //}

        public void RequestJoinLuckyWheel()
        {
            var req = new UpdateResourceRequest();
            req.UpdateGIDData();
            if (string.IsNullOrEmpty(req.token))
            {
                req.token = GameClient.Instance.UInfo.Gamer.Token;
            }
            this.client.SendRequest("RequestJoinLuckyWheel", LitJson.JsonMapper.ToJson(req),
                (data) =>
                {
                    var response = JsonMapper.ToObject<UpdateResourceResponse>(data);
                    if (ValidateResponse(response))
                    {
                        GameClient.Instance.UpdateUserInfo(response.UInfo, true);

                        //if (PopupLuckyWheel.instance)
                        //{
                        //    PopupLuckyWheel.instance.LoadPopup();
                        //    //PopupMessage.Create(MessagePopupType.TEXT, "JoinLuckyWheelSuccess");
                        //}
                        //hungnv AnalyticsManager.LogJoinEventLuckyWheel();
                    }
                },
                showLoading: true,
                ignoreError: false,
                (isNetworkErr, err) =>
                {
                });
        }

        public void RequestSpinLuckyWheel()
        {
            var req = new UpdateResourceRequest();
            req.UpdateGIDData();
            if (string.IsNullOrEmpty(req.token))
            {
                req.token = GameClient.Instance.UInfo.Gamer.Token;
            }
            this.client.SendRequest("RequestClaimLuckyWheel", LitJson.JsonMapper.ToJson(req),
                (data) =>
                {
                    var response = JsonMapper.ToObject<SpinLuckyWheelResponse>(data);
                    if (ValidateResponse(response))
                    {
                        GameClient.Instance.UpdateUserInfo(response.UInfo, true, false);

                        //if (PopupLuckyWheel.instance)
                        //{
                        //    PopupLuckyWheel.instance.Spin(response.rewardIdx);
                        //}
                    }
                },
                showLoading: true,
                ignoreError: false,
                (isNetworkErr, err) =>
                {
                });
        }
    }
}