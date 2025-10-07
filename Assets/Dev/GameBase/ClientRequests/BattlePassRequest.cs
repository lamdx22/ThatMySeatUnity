using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Hiker.Networks
{
    using Hiker.Networks.Data;
    using LitJson;
    using System;
    using System.Transactions;
    public partial class ServerLayer : MonoBehaviour
    {
        public void RequestClaimBattlePassItem(int itemIdx, bool isPremiumItem, System.Action<bool> onFinished)
        {
            var req = new BattlePassRequest();
            req.UpdateGIDData();
            req.UInfo = GameClient.Instance.UInfo;
            req.itemIdx = itemIdx;
            req.isPremium = isPremiumItem;

            if (string.IsNullOrEmpty(req.token))
            {
                req.token = GameClient.Instance.UInfo.Gamer.Token;
            }
            this.client.SendRequest("RequestClaimBattlePassItem", LitJson.JsonMapper.ToJson(req),
                (data) =>
                {
                    var response = JsonMapper.ToObject<BattlePassResponse>(data);
                    if (ValidateResponse(response))
                    {
                        GameClient.Instance.UpdateUserInfo(response.UInfo, true);
                        onFinished?.Invoke(true);
                    }
                    else
                    {
                        onFinished?.Invoke(false);
                    }
                },
                showLoading: true,
                ignoreError: false,
                (isNetworkErr, err) =>
                {
                });
        }

        public void RequestGetBattlePassData(System.Action<BattlePassResponse> onFinished)
        {
            var req = new UpdateResourceRequest();
            req.UpdateGIDData();
            req.UInfo = GameClient.Instance.UInfo;

            if (string.IsNullOrEmpty(req.token))
            {
                req.token = GameClient.Instance.UInfo.Gamer.Token;
            }
            this.client.SendRequest("RequestGetBattlePassData", LitJson.JsonMapper.ToJson(req),
                (data) =>
                {
                    var response = JsonMapper.ToObject<BattlePassResponse>(data);
                    if (ValidateResponse(response))
                    {
                        GameClient.Instance.UpdateUserInfo(response.UInfo, true);
                        onFinished?.Invoke(response);
                    }
                    else
                    {
                        onFinished?.Invoke(null);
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
