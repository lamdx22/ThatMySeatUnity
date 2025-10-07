using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Hiker.GUI
{
    using TMPro;
    using UnityEngine.UI;

    public class PopupMessage : GamePopupBase
    {
        public TMP_Text lblMessage;
        public float showTime = 2f;
        static PopupMessage Instance = null;

        public static void Create(MessagePopupType message_type, string message_content)
        {
            //if (PopupCloudEffect.instance)
            //{
            //    PopupCloudEffect.instance.CloseEffect();
            //}

            if (Instance == null)
            {
                Instance = GamePopupManager.Create<PopupMessage>("PopupMessage");
            }
            Instance.Show(message_type, message_content);
        }

        private void Show(MessagePopupType message_type, string message_content)
        {
            if (message_type == MessagePopupType.TEXT)
            {
                this.lblMessage.color = new Color32(255, 255, 255, 255);
            }
            else if (message_type == MessagePopupType.ERROR)
            {
                this.lblMessage.color = new Color32(255, 137, 137, 255);
            }

            this.lblMessage.text = message_content;

            this.gameObject.SetActive(true);
            this.StopAllCoroutines();
            this.StartCoroutine(this.CoShow(showTime));

            this.transform.SetAsLastSibling();
        }

        private IEnumerator CoShow(float showTime)
        {
            //appearAnimator.Play("PopupMessage", -1, 0);
            yield return new WaitForSecondsRealtime(showTime);
            OnClose();
        }
    }

    public enum MessagePopupType
    {
        TEXT,
        ERROR,
    }
}