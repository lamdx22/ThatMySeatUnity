using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Hiker.GUI
{
    using TMPro;
    using UnityEngine.UI;

    public class PopupNetworkLoading : GamePopupBase
    {
        public Image spLoading;
        public TMP_Text lbLoading;
        private float _TimeSinceRequest = float.MaxValue;

        public float TimeSinceRequest
        {
            get { return _TimeSinceRequest; }
            set { _TimeSinceRequest = value; }
        }
        static public PopupNetworkLoading Instance = null;

        public static void Dismiss()
        {
            if (Instance != null)
            {
                Instance.OnClose();
                Instance = null;
            }
        }

        public static void Create(string str, float time = 20f)
        {
            if (Instance == null)
            {
                Instance = GamePopupManager.Create<PopupNetworkLoading>("PopupNetworkLoading");
            }

            Instance.lbLoading.text = str;
            Instance.TimeSinceRequest = time;
            Instance.gameObject.SetActive(true);
        }

        //float dTime = 0.2f;
        //public void Update()
        //{
        //    dTime -= Time.unscaledDeltaTime;
        //    if (dTime <= 0)
        //    {
        //        spLoading.transform.Rotate(new Vector3(0, 0, -360 / 12));
        //        dTime = Random.Range(0.1f, 0.25f);
        //    }
        //    //base.Update();
        //}

        private void Update()
        {
            spLoading.transform.Rotate(Vector3.back, 0.3f * 360f * Time.unscaledDeltaTime, Space.Self);
        }
    }
}