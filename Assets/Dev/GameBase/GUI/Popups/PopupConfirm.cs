using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Hiker.GUI
{
    using TMPro;
    using UnityEngine.UI;

    public class PopupConfirm : GamePopupBase
    {
        [Header("PopupConfirm")]
        public TMP_Text lblContent, titleText;
        public Button btnAccept, btnCancel;

        public HorizontalOrVerticalLayoutGroup btnGrp;

        private System.Action YesAction { get; set; }
        private System.Action NoAction { get; set; }

        public static PopupConfirm Instance { get; set; }

        private static void Create()
        {
            //if (Instance == null)
            {
                Instance = GamePopupManager.Create<PopupConfirm>("PopupConfirm");
            }
        }

        public static void Create(string content, System.Action yes_action, bool hasNoBtn = false, string accept_label = "", string title = "")
        {
            Create();
            Instance.Init(content, yes_action, null, hasNoBtn, accept_label, title, false);
        }

        public static void Create(string content, System.Action yes_action, System.Action no_action, string accept_label = "", bool isReverse = false)
        {
            Create();
            Instance.Init(content, yes_action, no_action, true, accept_label, string.Empty, isReverse);
        }

        private void Init(string content, System.Action yes_action, System.Action no_action, bool hasNoBtn, string accept_label, string title, bool isReverse)
        {
            this.lblContent.text = content;

            var btnAgree = isReverse ? btnCancel : btnAccept;
            var btnDisagree = isReverse ? btnAccept : btnCancel;

            btnAgree.GetComponentInChildren<TMP_Text>().text = string.IsNullOrEmpty(accept_label) ? Localization.Get("ok") : accept_label;

            btnDisagree.gameObject.SetActive(hasNoBtn);
            if (hasNoBtn)
            {
                btnDisagree.GetComponentInChildren<TMP_Text>().text = Localization.Get("cancel");
            }

            btnAgree.onClick.AddListener(OnYesClick);
            btnDisagree.onClick.AddListener(OnNoClick);

            this.YesAction = yes_action;
            this.NoAction = no_action;

            btnGrp.reverseArrangement = isReverse;

            if (string.IsNullOrEmpty(title))
            {
                this.titleText.gameObject.SetActive(false);
            }
            else
            {
                this.titleText.gameObject.SetActive(true);
                this.titleText.text = title;
            }
        }

        public static void Dismiss(PopupConfirm instance)
        {
            if (Instance == instance)
            {
                Instance = null;
            }

            if (instance != null)
            {
                instance.OnClose();
            }
        }

        public void OnYesClick()
        {
            Dismiss(this);
            YesAction?.Invoke();
        }

        public void OnNoClick()
        {
            Dismiss(this);
            NoAction?.Invoke();
        }

        [UIDelegate]
        public override void OnClose()
        {
            if (btnCancel.gameObject.activeSelf)
            {
                base.OnClose();
            }
        }
    }
}