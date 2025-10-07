using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace Hiker.Networks
{
    public class HTTPClient : MonoBehaviour
    {
        protected string URL = "http://localhost:54910/";
        private static readonly bool ENCRYPT_DATA = true;

        public delegate void OnSendRequestSuccess();

        public const int REQUEST_TIME_OUT = 10;

        //private System.Action RetryAction { get; set; }

        public delegate void OnReceiveResponse(string responseData);
        public delegate void OnErrorResponse(bool isNetworkErr, string responseErr);

        public bool IsDisconnected
        {
            get
            {
                return Application.internetReachability == NetworkReachability.NotReachable;
            }
        }

        internal void OverrideURL(string url)
        {
            URL = url;
        }

        UnityWebRequest GetUnityRequest(string request_url, WWWForm form, int request_time_out)
        {
            UnityWebRequest webRequest = UnityWebRequest.Post(request_url, form);
            webRequest.timeout = request_time_out;
            if (request_url.StartsWith("https://"))
            {
                webRequest.certificateHandler = new HikerCertificateHandler();
                webRequest.disposeCertificateHandlerOnDispose = true;
            }
            //else
            //{
            //    webRequest.certificateHandler = null;
            //    webRequest.disposeCertificateHandlerOnDispose = false;
            //}
            return webRequest;
        }
        IEnumerator CoSendWebRequest(string request_url,
            WWWForm form,
            OnReceiveResponse onResponse,
            OnErrorResponse onFail,
            bool ignoreError,
            int request_time_out)
        {
            UnityWebRequest webRequest = GetUnityRequest(request_url, form, request_time_out);
            var async = webRequest.SendWebRequest();
            yield return async;
            if (webRequest.result == UnityWebRequest.Result.ConnectionError && ignoreError == false)
            {
                if (Hiker.GUI.PopupNetworkLoading.Instance)
                {
                    Hiker.GUI.PopupNetworkLoading.Instance.gameObject.SetActive(false);
                }
                string errMsg = webRequest.error;
                Hiker.GUI.PopupConfirm.Create(Localization.Get("TimeOutDisconnect"), () =>
                {
                    if (Hiker.GUI.PopupNetworkLoading.Instance)
                    {
                        Hiker.GUI.PopupNetworkLoading.Instance.gameObject.SetActive(true);
                    }
                    SendRequestPri(request_url, form, onResponse, onFail, ignoreError, request_time_out + REQUEST_TIME_OUT);
                },
                () =>
                {
                    onFail?.Invoke(true, errMsg);
                },
                Localization.Get("RetryBtn"));
            }
            else if (webRequest.result == UnityWebRequest.Result.ProtocolError && ignoreError == false)
            {
                if (Hiker.GUI.PopupNetworkLoading.Instance)
                {
                    Hiker.GUI.PopupNetworkLoading.Instance.gameObject.SetActive(false);
                }
                string errMsg = webRequest.error;
                Hiker.GUI.PopupConfirm.Create(webRequest.error, () =>
                {
                    if (Hiker.GUI.PopupNetworkLoading.Instance)
                    {
                        Hiker.GUI.PopupNetworkLoading.Instance.gameObject.SetActive(true);
                    }
                    SendRequestPri(request_url, form, onResponse, onFail, ignoreError);
                },
                () =>
                {
                    onFail?.Invoke(true, errMsg);
                },
                Localization.Get("RetryBtn"));
            }
            else if (webRequest.result == UnityWebRequest.Result.DataProcessingError && ignoreError == false)
            {
                string errMsg = webRequest.error;
                if (Hiker.GUI.PopupNetworkLoading.Instance)
                {
                    Hiker.GUI.PopupNetworkLoading.Instance.gameObject.SetActive(false);
                }
                Hiker.GUI.PopupConfirm.Create(webRequest.error, () =>
                {
                    if (Hiker.GUI.PopupNetworkLoading.Instance)
                    {
                        Hiker.GUI.PopupNetworkLoading.Instance.gameObject.SetActive(true);
                    }
                    SendRequestPri(request_url, form, onResponse, onFail, ignoreError);
                },
                () =>
                {
                    onFail?.Invoke(true, errMsg);
                },
                Localization.Get("RetryBtn"));
            }
            else
            {
                OnRequestFinish(webRequest, onResponse, onFail, ignoreError);
            }
            webRequest.Dispose();
        }

        void SendRequestPri(string request_url,
            WWWForm form,
            OnReceiveResponse onResponse,
            OnErrorResponse onFail,
            bool ignoreError,
            int request_time_out = 0)
        {
            if (request_time_out <= 0 || request_time_out > 15 * REQUEST_TIME_OUT) request_time_out = REQUEST_TIME_OUT;
            StartCoroutine(CoSendWebRequest(request_url, form, onResponse, onFail, ignoreError, request_time_out));
        }

        public void SendRequest(string funcName,
            string data,
            OnReceiveResponse onResponse = null,
            bool showLoading = true,
            bool ignoreError = false,
            OnErrorResponse onFail = null,
            byte[] binaryData = null,
            int timeOut = 0)
        {
            Hiker.HikerLog.LogDebugOnly("SendRequest " + funcName + " data " + data);

#if VIDEO_BUILD
            showLoading = false;
#endif
            if (showLoading)
            {
                if (Hiker.GUI.PopupNetworkLoading.Instance != null &&
                    Hiker.GUI.PopupNetworkLoading.Instance.gameObject.activeSelf)
                {
                    //Debug.Log("requesting...");
                }
                else
                {
                    Hiker.GUI.PopupNetworkLoading.Create(Localization.Get("NetworkLoading"));
                }
            }

            //if (funcName != "RequestUpdateDisplayName" && TutorialManager.IsShowing)
            //{
            //    showLoading = true;
            //    onFail = null;
            //}

            string request_url = string.Empty;
            if (URL.EndsWith('/'))
            {
                request_url = this.URL + "game/request";
            }
            else
            {
                request_url = this.URL + "/game/request";
            }

            string iv = ENCRYPT_DATA ? HikerAes.GenerateIV() : string.Empty;

            string compressed_data = ReadText.CompressString(data, iv, ENCRYPT_DATA);

            WWWForm form = new WWWForm();
            form.AddField(funcName, compressed_data);
            if (ENCRYPT_DATA)
            {
                form.AddField("iv", iv);
            }

            SendRequestPri(request_url, form, onResponse, onFail, ignoreError, timeOut);
        }

        void OnRequestFinish(UnityWebRequest webRequest,
            OnReceiveResponse onResponse, OnErrorResponse onFail, bool ignoreError)
        {
            Hiker.GUI.PopupNetworkLoading.Dismiss();
            bool isOk = PostProcessResponse(webRequest, ignoreError);

            if (isOk)
            {
                string responseStr = null;
                string iv = null;
                try
                {
                    var rescontent = webRequest.downloadHandler.text;
                    if (string.IsNullOrEmpty(rescontent) == false)
                    {
                        var res = LitJson.JsonMapper.ToObject<Dictionary<string, string>>(rescontent);
                        if (res.TryGetValue("er", out string er) && string.IsNullOrEmpty(er) == false)
                        {
                            onFail?.Invoke(false, er);
                            return;
                        }
                        else
                        {
                            if (res.TryGetValue("data", out string data))
                            {
                                responseStr = data;
                            }
                            if (res.TryGetValue("iv", out iv))
                            {

                            }
                        }
                    }

                }
                catch (System.NotSupportedException)
                {
                    responseStr = Localization.Get("NetworkError");
                }
                catch (System.Exception e)
                {
                    onFail?.Invoke(false, e.ToString());
                    return;
                }

                if (string.IsNullOrEmpty(responseStr))
                {
                    onResponse?.Invoke(string.Empty);
                }
                else if (ReadText.IsBase64String(responseStr) == false)
                {
#if DEBUG
                    Debug.LogError("[ERROR] Not base64 response str: " + responseStr);
#endif
                    if (ignoreError == false)
                    {
                        Hiker.GUI.PopupMessage.Create(Hiker.GUI.MessagePopupType.ERROR, Localization.Get("NetworkError"));
                    }
                    onFail?.Invoke(false, Localization.Get("NetworkError"));
                }
                else
                {
                    string decompressData = string.Empty;
                    try
                    {
                        decompressData = ReadText.DecompressString(responseStr, iv, ENCRYPT_DATA);
                    }
                    catch (System.Exception e)
                    {
#if DEBUG
                        Debug.LogError("Response: " + responseStr + "Exception: " + e.Message);
#endif
                        onFail?.Invoke(false, e.Message);
                        return;
                    }

                    Hiker.HikerLog.LogDebugOnly("Response: " + decompressData);
                    onResponse?.Invoke(decompressData);
                }
            }
            else
            {
                onFail?.Invoke(
                    webRequest != null && webRequest.result == UnityWebRequest.Result.ConnectionError, // is network problem
                    webRequest != null ? webRequest.error : string.Empty);
            }
        }

        bool PostProcessResponse(UnityWebRequest request, bool ignoreError)
        {
#if UNITY_EDITOR
            if (request == null)
            {
                Debug.Log("request null");
                return false;
            }
#endif
            //var requestState = request.State;
            //if (response == null)
            //{
            //    Debug.Log("respon null");
            //    Debug.Log(request.State);
            //    requestState = HTTPRequestStates.ConnectionTimedOut;
            //}

            //Debug.Log("PostProcessRespons : " + request.State);
            if (request.result == UnityWebRequest.Result.ConnectionError) // connection err
            {
                Hiker.HikerLog.LogDebugOnly(request.error);
                if (ignoreError == false)
                {
                    Hiker.GUI.PopupMessage.Create(Hiker.GUI.MessagePopupType.ERROR, request.error);
                }

                return false;
            }
            else if (request.result == UnityWebRequest.Result.ProtocolError)
            {
                switch (request.responseCode)
                {
                    default:
                        break;
                }
                Hiker.HikerLog.LogDebugOnly(request.error);
                if (ignoreError == false)
                {
                    Hiker.GUI.PopupMessage.Create(Hiker.GUI.MessagePopupType.ERROR, request.error);
                }

                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
