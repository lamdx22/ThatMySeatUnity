using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UILife : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Image iconExtra;
    [SerializeField] private AnimationCurve scaleCurve;
    public bool isExtraLife;
    public bool Live;
    public void SetData(bool live, bool isExtraLife)
    {
        this.Live = live;
        this.isExtraLife = isExtraLife;
        iconExtra.gameObject.SetActive(isExtraLife);
        icon.gameObject.SetActive(!isExtraLife);
        TweenAlpha(1, 0, 0);
    }

    public void SetData(bool isExtraLife)
    {
        iconExtra.gameObject.SetActive(isExtraLife);
        icon.gameObject.SetActive(!isExtraLife);
    }
    public void TweenAlpha(float start, float end, float duration)
    {
        if (isExtraLife)
        {
            iconExtra.TweenAlpha(start, end, duration);
        }
        else
        {
            icon.TweenAlpha(start, end, duration);
        }
    }
    public void TweenScale(float start, float end, float duration)
    {
        float d = duration * 0.5f;
        if (isExtraLife)
        {
            iconExtra.transform.localScale = Vector3.one * start;
            iconExtra.transform.DOScale(end, d);
            iconExtra.transform.DOScale(start, d).SetDelay(d);
        }
        else
        {
            icon.transform.localScale = Vector3.one * start;
            icon.transform.DOScale(end, d);
            icon.transform.DOScale(start, d).SetDelay(d);
        }
    }

}
