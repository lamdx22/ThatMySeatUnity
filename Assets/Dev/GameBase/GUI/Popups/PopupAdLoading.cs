using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Hiker.GUI
{
    using TMPro;
    using UnityEngine.UI;

    public class PopupAdLoading : GamePopupBase
    {
        private float _TimeSinceRequest = float.MaxValue;

        public float TimeSinceRequest
        {
            get { return _TimeSinceRequest; }
            set { _TimeSinceRequest = value; }
        }
        static public PopupAdLoading Instance = null;

        public static void Dismiss()
        {
            if (Instance != null)
            {
                Instance.OnClose();
                Instance = null;
            }
        }

        public static void Create()
        {
            if (Instance == null)
            {
                Instance = GamePopupManager.Create<PopupAdLoading>("PopupAdLoading");
            }
            Instance.gameObject.SetActive(true);
        }
    }
}