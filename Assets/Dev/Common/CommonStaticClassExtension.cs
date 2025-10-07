using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class CommonStaticClassExtension
{
    public static void TweenAlpha(this Image image, float start, float end, float duration)
    {
        Color color = image.color;
        DOTween.To(() => start, (a) => {
            color.a = a;
            image.color = color;
        }, 
        end,
        duration);
    }
    public static void DestroyChildTranform(this Transform trans)
    {
        int n = trans.childCount;
        for (int i = n - 1; i >= 0; i--)
        {
            Transform.DestroyImmediate(trans.GetChild(i).gameObject);
        }
    }
    public static int CovertIntNumber(this string text)
    {
        try
        {
            int n = int.Parse(text);
            return n;
        }
        catch
        {
            return int.MinValue;
        }
    }
}
