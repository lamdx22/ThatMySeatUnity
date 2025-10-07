using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class UIBannerAdsAdaptive : MonoBehaviour
{
    public enum BannerPosition
    {
        TOP,
        BOTTOM
    }
    [SerializeField] BannerPosition position;
    private RectTransform rectTransform;
    private static List<UIBannerAdsAdaptive> uiAdaptives = new List<UIBannerAdsAdaptive>();
    private void Awake()
    {
        uiAdaptives.Add(this);
        rectTransform = GetComponent<RectTransform>();
    }
    private void OnEnable()
    {
        //if (Database.Instance.GamerData.LevelMax >= FirebaseRemoteConfigController.GetADsLevelRequire())
        {
#if !CHEAT_APK
            SetUIAdaptive();
#endif
        }
    }
    public static void SetUIAdaptives()
    {
        ShowBgBanner();
        for (int i = 0; i < uiAdaptives.Count; i++)
        {
            uiAdaptives[i].SetUIAdaptive();
        }
    }
    public static void SetUIRemoveADs()
    {
        for (int i = 0; i < uiAdaptives.Count; i++)
        {
            uiAdaptives[i].SetUIRemoveAD();
        }
    }
    private static GameObject bannerBg;
    private void SetUIRemoveAD()
    {
        rectTransform.offsetMax = Vector2.zero;
        rectTransform.offsetMin = Vector2.zero;
        if (bannerBg)
        {
            Destroy(bannerBg);
        }
    }
    private void SetUIAdaptive()
    {
        /*if (Database.Instance.GamerData.PurchasedBlockAD)
        {
            return;
        }*/
        rectTransform.anchorMax = Vector3.one;
        rectTransform.anchorMin = Vector3.zero;
        if (position == BannerPosition.TOP)
        {
            BannerAdsCustomSize.GetBannerSizeInPixelByDeviceScreen(out int width, out int height);
            rectTransform.offsetMax = new Vector2(rectTransform.offsetMax.x, height);
        }
        else
        if (position == BannerPosition.BOTTOM)
        {
            BannerAdsCustomSize.GetBannerSizeInPixelByDeviceScreen(out int width, out int height);
            rectTransform.offsetMin = new Vector2(rectTransform.offsetMin.x, height);
        }
    }
    private static void ShowBgBanner()
    {
        /*if (!Database.Instance.GamerData.PurchasedBlockAD)*/
        {
            if (bannerBg == null)
            {
                BannerAdsCustomSize.GetBannerSizeInPixelByDeviceScreen(out int width, out int height);
                GameObject pref = Resources.Load<GameObject>("UIPrefabs/AdBannerBg");
                bannerBg = Instantiate(pref, UIManager.UIManagerInstance.UILayerTop.transform);
                RectTransform rect = bannerBg.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(rect.sizeDelta.x, height);
            }
            
        }
    }
    private void OnDestroy()
    {
        /*if (bannerBg)
        {
            Destroy(bannerBg);
        }*/
        uiAdaptives.Remove(this);
    }
}
