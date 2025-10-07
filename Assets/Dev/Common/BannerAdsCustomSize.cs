using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class BannerAdsCustomSize
{
    /// <summary>
    /// Dimensions (WxH) (points in iOS, dp in Android)
    /// link ref https://developers.is.com/ironsource-mobile/unity/banner-integration-unity/#step-1
    /// </summary>
    public static float Width = 320; //Standard Banner;
    public static float Height = 50; //Standard Banner;
    public static float offsetPercentHeightDP = 0;
    public static void GetBannerSizeInPixelByDeviceScreen(out int widthInPixel, out int heightInPixel)
    {
        widthInPixel = 0;
        heightInPixel = 0;
#if UNITY_ANDROID || UNITY_IOS
        /*float dpi = Screen.dpi;
        int dpiDef = 160; //160 dpi: la mat do diem anh mac dinh duoc su dung de tinh toan DP*/
        //float density = MaxSdkUtils.GetScreenDensity();
        float density = 3; // (Screen.dpi/160)
        widthInPixel = (int)(Width * density);
        heightInPixel = (int)(Height * (1 + offsetPercentHeightDP) * density);
#endif
    }
}
