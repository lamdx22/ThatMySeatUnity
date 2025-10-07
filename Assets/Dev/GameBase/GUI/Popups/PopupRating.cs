using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Hiker.Networks.Data;
namespace Hiker.GUI
{
    using UnityEngine.UI;

    public class PopupRating : GamePopupBase
    {
        public static PopupRating Instance;
        public List<GameObject> ListStars;
        public Button btnRate;
        private int Star { get; set; }
        public System.Action OnComplete;

        public static void Create(System.Action _OnComplete = null)
        {
            if (Instance == null)
            {
                var go = GamePopupManager.Create<PopupRating>("PopupRating");
                Instance = go.GetComponent<PopupRating>();
            }
            Instance.OnComplete = _OnComplete;
            Instance.Init();
        }

        private void Init()
        {
            foreach (var star in this.ListStars)
            {
                star.SetActive(false);
            }

            this.Star = 0;
            this.btnRate.interactable = false;
        }

        public static void Dismiss()
        {
            if (Instance != null)
            {
                Instance.OnClose();
                Instance = null;
            }
        }

        protected void OnCleanUp()
        {
            OnComplete?.Invoke();
            OnComplete = null;
        }

        [UIDelegate]
        public void OnStarToggleChanged(int _index)
        {
            var current_star_index = _index;
            if (current_star_index + 1 == this.Star) return;
            this.Star = current_star_index + 1;
            this.btnRate.interactable = true;

            for (int i = 0; i < this.ListStars.Count; i++)
            {
                this.ListStars[i].SetActive(i <= current_star_index);
            }
        }

        [UIDelegate]
        public void OnRateClick()
        {
            if (this.Star == 5)
            {
                var storeURL = ConfigManager.GetStoreURL();
                Application.OpenURL(storeURL);
                Dismiss();
            }
            else
            {
                Dismiss();
            }

            PlayerPrefs.SetInt("UserRate", Star);
        }

        //[Beebyte.Obfuscator.SkipRename]
        //public void OnReviewClick()
        //{
        //    var content = this.InputReview.text.Trim();

        //    if (string.IsNullOrEmpty(content))
        //    {
        //        PopupMessage.Create(MessagePopupType.TEXT, Localization.Get("ReviewEmptyWarning"));
        //    }
        //    else
        //    {
        //        //GameClient.instance.RequestSendReview(content);
        //        Dismiss();
        //        PopupMessage.Create(MessagePopupType.TEXT, Localization.Get("ThankForReview"));
        //    }
        //}
    }
}
