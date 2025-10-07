using UnityEngine;

public class HikerGameVersion
{
    public const int GameVersion = 100;
#if DEV_ENV
    private const int GameDevVersion = 100;
#endif
    private static bool hasGetAndroidBundleVersionCode;
    private static int bundleVersionCode;
    public static int GetGameVersion()
    {
#if DEV_ENV
        return GameDevVersion;
#endif
        return GameVersion;
    }

    public static string GetGameVersionString()
    {
        int minor = GetGameVersion() % 100;
        int major = GetGameVersion() / 100;
        var ver = string.Empty;
        if (major > 99)
        {
            ver = string.Format("v{0}.{1}.{2}", major / 100, major % 100, minor);
        }
        else if (major > 9)
        {
            ver = string.Format("v{0}.{1}.{2}", major / 10, major % 10, minor);
        }
        else
        {
            ver = string.Format("v{0}.{1}.{2}", major, 0, minor);
        }
        if (Application.platform == RuntimePlatform.Android)
        {
            GetAndroidBundleVersionCode();
        }
        return ver + $".b{bundleVersionCode}";
    }
    private static int GetAndroidBundleVersionCode()
    {
        if (hasGetAndroidBundleVersionCode == false)
        {
            hasGetAndroidBundleVersionCode = true;
            if (Application.platform == RuntimePlatform.Android)
            {
                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                using (AndroidJavaObject packageManager = currentActivity.Call<AndroidJavaObject>("getPackageManager"))
                using (AndroidJavaObject packageInfo = packageManager.Call<AndroidJavaObject>("getPackageInfo", currentActivity.Call<string>("getPackageName"), 0))
                {
                    bundleVersionCode = packageInfo.Get<int>("versionCode"); // Nếu dùng API 28+ có thể cần đổi thành "longVersionCode"
                }
            }
        }
        return bundleVersionCode;
    }
}