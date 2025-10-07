using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    private float timeInterval = 0;
    private static DateTime dailyGiftResetTime;
    private static bool dailyGiftNeedReset;
    private static bool start;
    public static void OnStart()
    {
        GetDataDailyGift();
        start = true;
    }
    private void Update()
    {
        if (start)
        {
            timeInterval -= Time.deltaTime;
            if (timeInterval <= 0)
            {
                timeInterval = 1;
                ResetDailyGift();
            }
        }
    }
    public static void GetDataDailyGift()
    {
    }
    public static void ResetDailyGift()
    {
    }
    public static TimeSpan DailyGiftTimeReset => dailyGiftResetTime - DateTime.Now;
}
