using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Hiker.GUI
{
    using DG.Tweening;
    using System;
    using TMPro;
    using UnityEngine.UI;

    public class ResourceDisplay : MonoBehaviour
    {
        public TMP_Text lbCount;
        public Image icon;
        public bool canInfinite = false;
        public bool getShorten = true;
        public GameObject infiniteGrp;

        [SerializeField]
        private string ResourceName;
        [SerializeField]
        private bool isGTTG = false;

        public long CurVal { get; private set; } = -10202020;

        private long tempVal = 0;

        bool isDelaying = false;
        //Coroutine tweenCo = null;

        float resetScaleIcon = 0.3f;
        private void Update()
        {
            if (resetScaleIcon > 0f)
            {
                resetScaleIcon -= Time.unscaledDeltaTime;
                if (resetScaleIcon <= 0f)
                {
                    if (icon)
                        icon.transform.localScale = Vector3.one;
                }
            }
        }
        //IEnumerator CoTweenValue(long targetVal, float t, System.Action<long, bool> updateVisualAction)
        //{
        //    isTweening = true;
        //    float curTime = 0f;
        //    while (curTime < t && t > 0f)
        //    {
        //        tempVal = CurVal + (targetVal - CurVal) * Mathf.FloorToInt(curTime * 100f / t) / 100;
        //        updateVisualAction?.Invoke(tempVal, false);
        //        yield return null;
        //        curTime += Time.unscaledDeltaTime;
        //    }
        //    tempVal = targetVal;
        //    updateVisualAction?.Invoke(targetVal, true);
        //    isTweening = false;
        //}
        //public void StartTweenValue(long targetVal, float t)
        //{
        //    if (isTweening)
        //    {
        //        CurVal = tempVal;
        //    }
        //    if (tweenCo != null)
        //    {
        //        StopCoroutine(tweenCo);
        //    }
        //    tweenCo = StartCoroutine(CoTweenValue(targetVal, t, UpdateValue));
        //}
        //public void TweenPlusGold(long addingGold, float t)
        //{
        //    StartTweenValue(CurVal + addingGold, t);
        //}
        void UpdateValue(long val, bool isUpdateCurVal)
        {
            if (icon && icon.transform)
            {
                var tweener = icon.transform.DOShakeScale(0.3f, new Vector3(0.1f, 0.1f, 0), 1, 0);
                tweener.timeScale = 1f;
            }

            if (lbCount)
            {
                lbCount.text = ConfigManager.GetResourceCountString(val, canInfinite, getShorten);
            }

            if (infiniteGrp)
            {
                infiniteGrp.gameObject.SetActive(val > ConfigManager.UnlimitBound && canInfinite);
            }

            if (isUpdateCurVal)
            {
                CurVal = val;
            }

            resetScaleIcon = 0.4f;
        }

        public void UpdateValue(long val)
        {
            if (val != CurVal)
            {
                //if (tweenCo != null)
                //{
                //    StopCoroutine(tweenCo);
                //}
                UpdateValue(val, true);
            }
        }

        public void DelaySync(bool isDelay)
        {
            isDelaying = isDelay;
        }

        public void SyncNetworkData()
        {
            if (GameClient.Instance == null) return;
            if (isDelaying) return;

            var uInfo = GameClient.Instance.UInfo;
            if (uInfo == null || uInfo.Gamer == null) return;

            if (isGTTG && uInfo.ListGTTGs == null)
            {
                UpdateValue(0);
            }
            else
            if (isGTTG == false && uInfo.ListMaterials == null)
            {
                UpdateValue(0);
            }
            else if (isGTTG)
            {
                long gold = 0;

                for (int i = 0; i < uInfo.ListGTTGs.Count; i++)
                {
                    var mat = uInfo.ListGTTGs[i];
                    if (mat.Name == ResourceName)
                    {
                        gold = mat.Val;
                        break;
                    }
                }
                UpdateValue(gold);
            }
            else
            {
                long gold = 0;
                for (int i = 0; i < uInfo.ListMaterials.Count; i++)
                {
                    var mat = uInfo.ListMaterials[i];
                    if (mat.Name == ResourceName)
                    {
                        gold = mat.Num;
                        break;
                    }
                }
                UpdateValue(gold);
            }
        }
    }
}
