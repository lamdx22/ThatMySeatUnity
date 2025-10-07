using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.UI;

public static class Utils
{
    public static void DoAction(MonoBehaviour go, System.Action action, float wait)
    {
        go.StartCoroutine(CoDoAction(action, wait));
    }
    public static void DoActionDelayFrame(MonoBehaviour go, System.Action action, int frame)
    {
        go.StartCoroutine(CoDoActionDelayFrame(action, frame));
    }
    private static IEnumerator CoDoActionDelayFrame(System.Action action, int frame)
    {
        for (int i = 0; i < frame; i++)
        {
            yield return null;
        }
        action?.Invoke();
    }
    private static IEnumerator CoDoAction(System.Action action, float wait)
    {
        yield return new WaitForSeconds(wait);
        action?.Invoke();
    }
    public static float GetDurationAnimationByName(Animator animator, string animationName)
    {
        var clips = animator.runtimeAnimatorController.animationClips;
        foreach (AnimationClip clip in clips)
        {
            if (clip.name.Contains(animationName))
            {
                return clip.length;
            }
        }
        return 0;
    }

    public static Vector2 GetRandomPositionWithinCircleOfRadius(Vector2 center, float radius) 
    {
        //https://stackoverflow.com/questions/5837572/generate-a-random-point-within-a-circle-uniformly
        System.Random rand = new System.Random();
        float random = rand.Next(0, 100) * 0.01f;
        float alpha = random * 2 * Mathf.PI;
        float x = center.x + radius * Mathf.Cos(alpha);
        float y = center.y + radius * Mathf.Sin(alpha);
        return new Vector2(x, y);
    }
    public static bool TakeRate(double rate)
    {
        //Returns a random floating-point number that is greater than or equal to 0.0, and less than 1.0.
        /*
            Random numbers from a Random object with an auto-generated seed:
            0.04937517  0.44618494  0.83879212  0.43139707  0.36163507  0.11024451
         */
        System.Random r = new System.Random();
        return r.NextDouble() * 100 <= rate;
    }
    public static void SetLayer(this GameObject gameObject, int layer, bool includeChild)
    {
        gameObject.layer = layer;
        int n = gameObject.transform.childCount;
        if (includeChild)
        {
            for (int i = 0; i < n; i++)
            {
                Transform c = gameObject.transform.GetChild(i);
                c.gameObject.SetLayer(layer, includeChild);
            }
        }
    }
    public static bool IsPointerOverUI()
    {
#if UNITY_EDITOR
        return EventSystem.current.IsPointerOverGameObject();
#else
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            return EventSystem.current.IsPointerOverGameObject(touch.fingerId);
        }
        return false;
#endif
    }
    public static void UISelectableVibration()
    {
        //TODO: check setting Vibrate == true
        if (Application.isMobilePlatform)
        {
#if UNITY_IOS
            Vibration.VibrateIOS(ImpactFeedbackStyle.Light);
#elif UNITY_ANDROID
            Vibration.VibrateAndroid(15);
#endif
        }
    }
    public static void UISelectableVibration2()
    {
        //TODO: check setting Vibrate == true
        if (Application.isMobilePlatform)
        {
            Vibration.VibratePop();
        }
    }
    public static IEnumerator ScrollVerticalCoroutine(this ScrollRect scrollRect, RectTransform target, float scrollSpeed = 5)
    {
        /*float targetY = 1 - (target.anchoredPosition.y / *//*scrollRect.content.rect.height*//*2160f);
        float startY = scrollRect.normalizedPosition.y;
        float time = 0;

        while (time < 1)
        {
            time += Time.deltaTime * scrollSpeed;
            scrollRect.normalizedPosition = new Vector2(0, Mathf.Lerp(startY, targetY, time));
            yield return null;
        }*/
        yield return null;
        Vector2 position =
            (Vector2)scrollRect.transform.InverseTransformPoint(scrollRect.content.position)
            - (Vector2)scrollRect.transform.InverseTransformPoint(target.position);
        scrollRect.content.anchoredPosition = new Vector2(scrollRect.content.anchoredPosition.x, position.y);
    }
}
