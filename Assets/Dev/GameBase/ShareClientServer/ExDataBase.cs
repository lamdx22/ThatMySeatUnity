using System.Collections;
using System.Collections.Generic;

namespace Hiker.Networks.Data
{
    public enum ERROR_CODE
    {
        OK,
        UNKNOW_ERROR,
        INVALIDATE_ACCESS_TOKEN,
        DISPLAY_MESSAGE,
        DISPLAY_MESSAGE_AND_QUIT,
        CONFIG_VERSION_INVALID,
        GAME_VERSION_INVALID,
        IAP_PACKAGE_NOT_TRUE,
        IAP_TRANSACTION_EXISTED,
        INVALID_REQUEST,
        NOT_FINISHED_BATTLE,
        INVALID_INSTALL,
        LOGIN_NEED_SIGN,
        INVALID_SIGNATURE,
        //USER_NAME_NOT_EXIST,
        //USER_NAME_EXIST,
        //USER_NAME_INVALID,
        //USER_NAME_CHANGED,
    }

    public class ExDataBase
    {
        public string ErrorMessage { get; set; }
        public ERROR_CODE ErrorCode { get; set; }

        public ExDataBase()
        {
            ErrorCode = ERROR_CODE.OK;
        }
    }

    public class GIDRequest
    {
        public long GID;
        public string token;
        public long rqTime;
        public int ver;
        public string configVer;
        public string platform;
        public string lang;
        public string[] props;

        public void UpdateGIDData()
        {
#if !SERVER_CODE
            GID = GameClient.Instance.GID;
            token = GameClient.Instance.AccessToken;
            ver = GameClient.GameVersion;
            configVer = GameClient.Instance.ConfigVersion;
            platform = GameClient.Instance.Platform;
            lang = ConfigManager.Language;
#endif
            rqTime = TimeUtils.Now.Ticks;
        }
    }
}
