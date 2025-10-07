
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

using LitJson;
using Hiker.Networks.Data;
using Hiker.GUI;
using System;
using System.Globalization;

public class UnityIAPManager : MonoBehaviour
#if IAP_BUILD
    , IDetailedStoreListener
#endif
{
    public static UnityIAPManager instance;
#if IAP_BUILD

    private static IStoreController m_StoreController;          // The Unity Purchasing system.
    private static IExtensionProvider m_StoreExtensionProvider; // The store-specific Purchasing subsystems.

    //private StorePackType packageType;
    //private int packageIndex;
    private bool isInited = false;

    //public List<CachedProduct> purchasedProducts;
    //public string processingProduct = null;
    private List<Product> mListProcessingProduct = new List<Product>();
    public Product cacheSuccessProduct { get; private set; }
    public DateTime LastShowIAP { get; private set; } = DateTime.MinValue;
    public bool ProcessingIAP { get; private set; } = false;

    public bool IsInitialized()
    {
        // Only say we are initialized if both the Purchasing references are set.
        return m_StoreController != null && m_StoreExtensionProvider != null;
    }

    public bool IsInited { get { return isInited; } }

    private void Awake()
    {
        if (instance) return;
        instance = this;
        this.isInited = false;
    }

    void Start()
    {
        //// If we haven't set up the Unity Purchasing reference
        //if (m_StoreController == null)
        //{
        //    // Begin to configure our connection to Purchasing
        //    InitializePurchasing();
        //}
    }

    //    public bool CheckCachedPurchasedProducts()
    //    {
    //#if UNITY_EDITOR
    //        PlayerPrefs.DeleteKey("products");
    //#endif
    //        if (purchasedProducts == null)
    //        {
    //            string str = PlayerPrefs.GetString("products");
    //            Debug.Log(str);
    //            if (str != null)
    //            {
    //                try
    //                {
    //                    purchasedProducts = JsonMapper.ToObject<List<CachedProduct>>(str);
    //                }
    //                catch
    //                {
    //                    purchasedProducts = null;
    //                }
    //            }
    //        }
    //        if (purchasedProducts == null) purchasedProducts = new List<CachedProduct>();
    //        if (purchasedProducts.Count > 0)
    //        {
    //            if (purchasedProducts[0] != null && purchasedProducts[0].productId != null)
    //            {
    //                OnPurchaseSuccessful(purchasedProducts[0].productId, purchasedProducts[0].receipt, true);
    //                return true;
    //            }
    //            else
    //            {
    //                purchasedProducts.RemoveAt(0);
    //                return CheckCachedPurchasedProducts();
    //            }
    //        }
    //        return false;
    //    }

    private void Update()
    {
        if (!this.isInited && InitializeUGS.instance && InitializeUGS.instance.IsInited && ConfigManager.loaded)
        {
            this.InitializePurchasing();
        }
        else
        {

        }
    }

    private void InitOffers(ConfigurationBuilder builder, Dictionary<string, OfferStoreConfig> offerCfgs)
    {
        foreach (var pkg in offerCfgs)
        {
            var cfg = pkg.Value;
            var pkgName = pkg.Key;

            if (cfg != null && string.IsNullOrEmpty(cfg.StoreId) == false)
            {
                string fullStoreId = CashShopUtils.GetProductPackage(cfg.StoreId);

                builder.AddProduct(pkgName,
#if UNITY_IOS
                    cfg.IsNonConsum ? ProductType.NonConsumable : ProductType.Consumable,
#else
                    ProductType.Consumable,
#endif
                    new IDs
                    {
                        { fullStoreId, AppleAppStore.Name },
                        { fullStoreId, GooglePlay.Name }
                    }
                    );
            }
        }
    }

    public void ReInitializePurchasing()
    {
        if (this.isInited == true && this.IsInitialized() == false)
        {
            InitializePurchasing();
        }
    }
    //[Beebyte.Obfuscator.ObfuscateLiterals]
    private void InitializePurchasing()
    {
        if (this.IsInitialized()) return;
        if (ConfigManager.cashShopConfig == null) return;
        if (GameClient.instance == null || GameClient.instance.UInfo == null || GameClient.instance.UInfo.Gamer == null) return;
        //if (GameClient.instance.UInfo.GID <= 0) return;
        //if (GameClient.Instance.UInfo.gamer.IsGuest()) return;

        //if (SocialManager.Instance.IsAuthenticated == false ||
        //    string.IsNullOrEmpty(SocialManager.Instance.SocialID) == true)
        //{
        //    return;
        //}

        // Create a builder, first passing in a suite of Unity provided stores.
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        var offersConfigs = ConfigManager.cashShopConfig["Offers"];

        var cfgs = LitJson.JsonMapper.ToObject<Dictionary<string, OfferStoreConfig>>(offersConfigs.ToJson());
        InitOffers(builder, cfgs);

#if UNITY_IOS
        builder.Configure<IAppleConfiguration>().SetApplePromotionalPurchaseInterceptorCallback(OnPromotionalPurchase);
#endif
        UnityPurchasing.Initialize(this, builder);
        this.isInited = true;
    }

    IAppleExtensions m_AppleExtensions = null;

    void UpdateStorePromotionOrder(List<Product> products)
    {
        //Debug.Log("Setting Store Promotion Order.");

        if (products != null && m_AppleExtensions != null)
        {
            m_AppleExtensions.SetStorePromotionOrder(products);
        }
    }

    void FetchStorePromotionOrderSuccess(List<Product> products)
    {
        //Debug.Log($"Current Promotion Order:");
        //foreach (var product in products)
        //{
        //    Debug.Log(product.definition.id);
        //}

        UpdateStorePromotionOrder(products);
    }

    void FetchStorePromotionOrderFailure()
    {
        //Debug.Log("Could not fetch Store Promotion Order.");
    }

    public void RevertToDefaultPromotionOrder()
    {
        UpdateStorePromotionOrder(new List<Product>());
    }
    void HidePromotedProduct(Product product)
    {
        //Debug.Log($"Setting Store Promotion Visibility for {product.definition.id} to hidden.");
#if UNITY_IOS
        if (m_AppleExtensions != null)
        {
            m_AppleExtensions.SetStorePromotionVisibility(product, AppleStorePromotionVisibility.Hide);

            m_AppleExtensions.FetchStorePromotionVisibility(product, FetchStorePromotionVisibilitySuccess, FetchStorePromotionVisibilityFailure);
        }
#endif
    }

    void FetchStorePromotionVisibilitySuccess(string productId, AppleStorePromotionVisibility visibility)
    {
        //Debug.Log($"Current Promotion Visibility for {productId}: {visibility}");
    }

    void FetchStorePromotionVisibilityFailure()
    {
        Debug.Log("Could not fetch Store Promotion Visibility.");
    }

    void OnPromotionalPurchase(Product item)
    {
        //Debug.Log("Attempted promotional purchase: " + item.definition.id);

        // Promotional purchase has been detected. Handle this event by, e.g. presenting a parental gate.
        // Here, for demonstration purposes only, we will wait five seconds before continuing the purchase.
        StartCoroutine(ContinuePromotionalPurchases());
    }

    IEnumerator<WaitForSeconds> ContinuePromotionalPurchases()
    {
        //Debug.Log("Continuing promotional purchases in 5 seconds");
        //yield return new WaitForSeconds(5);
        yield return null;
        //Debug.Log("Continuing promotional purchases now");
        m_AppleExtensions.ContinuePromotionalPurchases(); // iOS and tvOS only; does nothing on Mac
    }

    [GUIDelegate]
    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        m_StoreController = controller;
        m_StoreExtensionProvider = extensions;

#if UNITY_IOS
        m_AppleExtensions = extensions.GetExtension<IAppleExtensions>();
        m_AppleExtensions.FetchStorePromotionOrder(FetchStorePromotionOrderSuccess, FetchStorePromotionOrderFailure);
#endif
        //Debug.Log("Init IAP success");

        OnInitializedShop();
    }

    public void RestoreTransactions()
    {
//#if IAP_BUILD
//        if (UnityIAPManager.instance.CheckLoginToPurchase() == false)
//        {
//            return;
//        }
//#endif
#if UNITY_IOS
        if (IsInitialized())
        {
            m_StoreExtensionProvider.GetExtension<IAppleExtensions>().RestoreTransactions((result, err) =>
            {
                if (result)
                {
                    //Debug.Log("Restoration process succeed");
                    PopupMessage.Create(MessagePopupType.TEXT, Localization.Get("RestorationSuccess"));
                }
                else
                {
                    //Debug.Log("Restoration failed");
                    PopupMessage.Create(MessagePopupType.TEXT, Localization.Get("RestorationFail"));
                    Debug.LogError(err);
                }
            });
        }
        else
        {
            Debug.LogWarning("BuyProductID FAIL. Not initialized.");
        }
#endif
    }

    bool IsInitedShop = false;
    public void OnInitializedShop()
    {
        if (IsInitedShop) return;
        IsInitedShop = true;

        if (ScreenMain.instance)
        {
            ScreenMain.instance.OnInitializedShop();
        }

        if (PopupNoAds24h.instance)
        {
            PopupNoAds24h.instance.GetComponent<IAPPackageInfo>().UpdateInfo();
        }

        if (PopupNoAds.instance)
        {
            PopupNoAds.instance.GetComponent<IAPPackageInfo>().UpdateInfo();
        }
    }

    [GUIDelegate]
    public void OnInitializeFailed(InitializationFailureReason error)
    {
        Debug.LogWarning(error.ToString());
    }

    public void BuyStorePack(string packageName, string where)
    {
        if (CheckPurchaseIsMissing(packageName)) return;
        var product = m_StoreController.products.WithID(packageName);
        this.BuyProduct(product, where);
    }

    public bool CheckPurchaseIsMissing(string productID)
    {
        if (mListProcessingProduct.Count > 0)
        {
            Product p = mListProcessingProduct.Find(e => e.definition.id == productID);

            return p != null;
        }

        return false;
        //if (this.purchasedProducts == null || this.purchasedProducts.Count <= 0) return false;
        //return this.purchasedProducts.Find(e => e.productId == key) != null;
    }

    public bool CheckLoginToPurchase()
    {
        /*
        if (GameClient.instance.UInfo != null && GameClient.instance.UInfo.Gamer.IsWalletAccount())
        {
            if (IsInitialized() == false)
            {
                ReInitializePurchasing();
            }
            else
            {
                return true;
            }
        }
        else if (SocialManager.Instance && SocialManager.Instance.IsAuthenticated && string.IsNullOrEmpty(SocialManager.Instance.SocialID) == false)
        {
            if (IsInitialized() == false)
            {
                ReInitializePurchasing();
            }
            else
            {
                return true;
            }
        }
        else
        {
            string mess = "";
            if (GameClient.Instance.IsSubmit)
            {
#if UNITY_ANDROID
                    mess = Localization.Get("Mes_NeedLoginGooglePlayToBuyPackage");
#elif UNITY_IOS
                    mess = Localization.Get("Mes_NeedLoginGameCenterToBuyPackage");
#endif
            }
            else
            {
#if UNITY_ANDROID
                    mess = Localization.Get("Mes_NeedLoginGooglePlayToBuyPackageNotSubmit");
#elif UNITY_IOS
                    mess = Localization.Get("Mes_NeedLoginGameCenterToBuyPackageNotSubmit");
#endif
            }

            //PopupConfirm.Create(
            //    mess,
            //    () =>
            //    {
            //        SocialManager.Instance.LinkAccount();

            //        //if (ScreenManager.instance.CurrentScreen == GAME_SCREEN.ShopScreen)
            //        //{
            //        //    ScreenManager.setScreen(GAME_SCREEN.BaseMapScreen);
            //        //}
            //    },
            //    null,
            //    Localization.Get("GUI_Login"));

            if (string.IsNullOrEmpty(mess) == false) PopupMessage.Create(MessagePopupType.TEXT, mess);
        }
        */
        return false;
    }

    public static string sourceRequest = string.Empty;
    private void BuyProduct(Product product, string where)
    {
        if (IsInitialized())
        {
            if (product != null && product.availableToPurchase)
            {
                LastShowIAP = DateTime.UtcNow;
                ProcessingIAP = true;

                sourceRequest = where;
                //Debug.LogWarning(string.Format("Purchasing product asychronously: {0}", product.definition.id));
                m_StoreController.InitiatePurchase(product);
                Hiker.GUI.PopupNetworkLoading.Create(string.Empty);
            }
            else
            {
                Hiker.GUI.PopupMessage.Create(Hiker.GUI.MessagePopupType.TEXT, Localization.Get("iap_not_init"));
                //Debug.LogWarning("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
            }
        }
        else
        {
            Hiker.GUI.PopupMessage.Create(Hiker.GUI.MessagePopupType.TEXT, Localization.Get("BuyProductID FAIL. Not initialized."));
            //Debug.LogWarning("BuyProductID FAIL. Not initialized.");
        }
    }

    [GUIDelegate]
    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
    {
        LastShowIAP = DateTime.UtcNow;
        ProcessingIAP = false;
        Hiker.GUI.PopupNetworkLoading.Dismiss();
        if (mListProcessingProduct.Count > 0)
        {
            if (mListProcessingProduct.Exists(u => u.transactionID == e.purchasedProduct.transactionID) == false)
            {
                mListProcessingProduct.Add(e.purchasedProduct);
            }
        }
        else
        {
            mListProcessingProduct.Add(e.purchasedProduct);
        }

        if (e.purchasedProduct.hasReceipt)
        {
            OnPurchaseSuccessful(e.purchasedProduct, sourceRequest);
        }

        return PurchaseProcessingResult.Pending;
    }

    public bool HaveMissingProduct()
    {
        return mListProcessingProduct.Count > 0;
    }

    public bool CheckListProcessingProduct()
    {
        if (IsInitialized() == false || isInited == false) return false;

        if (mListProcessingProduct.Count > 0)
        {
            OnPurchaseSuccessful(mListProcessingProduct[0], "old_purchase");
            return true;
        }
        return false;
    }

    //public void AddProductToCache(Product product)
    //{
    //    if (purchasedProducts == null)
    //        return;
    //    var exist = purchasedProducts.Find(e => e.productId == product.definition.id) != null;
    //    if (!exist)
    //    {
    //        purchasedProducts.Add(new CachedProduct(product.definition.id, product.receipt));
    //        var str = JsonMapper.ToJson(purchasedProducts);
    //        Debug.Log("cache " + str);
    //        PlayerPrefs.SetString("products", str);
    //    }
    //}

    //public void RemoveProductFromCache(string productId)
    //{
    //    if (purchasedProducts == null)
    //        return;
    //    CachedProduct cachedProduct = purchasedProducts.Find(e => e.productId == productId);
    //    if (cachedProduct != null)
    //    {
    //        purchasedProducts.Remove(cachedProduct);
    //        var str = JsonMapper.ToJson(purchasedProducts);
    //        PlayerPrefs.SetString("products", str);
    //    }
    //}

    public void OnPurchaseSuccessful(Product product, string where, bool missedOrder = false)
    {
        string producId = product.definition.id;
        string receipt = product.receipt;
        string transID = product.transactionID;

        if (product.definition.type == ProductType.NonConsumable)
        {
            HidePromotedProduct(product);
        }

        OnPurchaseSuccessful(producId, receipt, transID, where, missedOrder);
        cacheSuccessProduct = product;
    }

    public void OnPurchaseSuccessful(string producId, string receipt, string transID, string where, bool missedOrder = false)
    {
        if (GameClient.instance == null ||
            GameClient.instance.UInfo == null ||
            GameClient.instance.UInfo.ListOffers == null) return;

        var offerData = GameClient.instance.UInfo.ListOffers.Find(e => e.PackageName == producId);
        if (offerData == null)
        {
            return;
        }

        var config = CashShopUtils.GetOfferConfig(offerData.PackageName);

#if AF_VALIDATE && !UNITY_EDITOR
        GameClient.instance.srvLayer.RequestLogUnityIAP(producId, transID, where);
#else
        GameClient.instance.srvLayer.RequestPurchaseOffer(producId, transID, receipt, where);
#endif
    }

    public Product GetLocalProduct(string product_id)
    {
        if (m_StoreController == null)
        {
            //Debug.Log("IAP must be initialized before purchasing");
            return null;
        }

        var product = m_StoreController.products.WithID(product_id);
        return product;
    }

    public System.Decimal GetLocalPriceValue(string product_id)
    {
        if (m_StoreController == null)
        {
            //Debug.Log("IAP must be initialized before purchasing");
            return 0;
        }

        var product = m_StoreController.products.WithID(product_id);
        if (product != null)
        {
            return product.metadata.localizedPrice;
        }

        return 0;
    }

    public void RemoveProcessingProduct(string transID)
    {
        Product p = mListProcessingProduct.Find(e => e.transactionID == transID);
        if (p != null)
            mListProcessingProduct.Remove(p);
    }

    //[Beebyte.Obfuscator.ObfuscateLiterals]
    public void ConfirmPendingPurchase(string transID, bool isFirstPurchase = true)
    {
        if (mListProcessingProduct.Count > 0)
        {
            Product p = mListProcessingProduct.Find(e => e.transactionID == transID);
            if (p != null)
            {
                m_StoreController.ConfirmPendingPurchase(p);
                mListProcessingProduct.Remove(p);

                var producId = p.definition.id;
                ////int index = producId.IndexOf('_');
                ////string typeStr = producId.Substring(0, index);
                ////string offerName = producId.Substring(index + 1, producId.Length - index - 1);

                ////ShopConfig.EShopItemType type = (ShopConfig.EShopItemType)Enum.Parse(typeof(ShopConfig.EShopItemType), typeStr);

                ////var offerCfg = HTTP.Instance.UInfo.GetShopItemCfg(offerName, type);
                //var offer = GameClient.instance.UInfo.ListOffers.Find(e => e.PackageName == producId);
                //var offerCfg = offer.GetConfig();

                //string priceStr = offerCfg.Price.Substring(1);
                //var price = float.Parse(priceStr);

                //string type = "Offer";

                //if (isFirstPurchase)
                //{
                //    var revenue = p.metadata.localizedPrice;
                //    var netRateRevenue = 0.63m;
                //    revenue *= netRateRevenue;

                //    AnalyticsManager.LogPurchase(type,
                //        producId,
                //        revenue.ToString(System.Globalization.CultureInfo.InvariantCulture),
                //        p.metadata.isoCurrencyCode);

                //    //if (GameClient.instance.UInfo.Gamer.PurchaseCount == 0)
                //    //{
                //    //    AnalyticsManager.LogEvent("FIRST_IAP",
                //    //        new AnalyticsParameter("Price", price));

                //    //    var ts = GameClient.instance.ServerTime - GameClient.instance.UInfo.Gamer.RegisterTime;
                //    //    var d = (int)Mathf.Round((float)ts.TotalDays);
                //    //    AnalyticsManager.SetUserProperty("FirstIAP", d.ToString("D3"));
                //    //}
                //}
            }
        }

        CheckListProcessingProduct();
    }

    [GUIDelegate]
    public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
    {
        LastShowIAP = DateTime.UtcNow;
        ProcessingIAP = false;
        Hiker.GUI.PopupNetworkLoading.Dismiss();
        Hiker.HikerLog.LogDebugOnly(failureDescription.message);
    }

    /// <summary>
    /// Deprecated
    /// </summary>
    /// <param name="error"></param>
    /// <param name="message"></param>
    /// <exception cref="NotImplementedException"></exception>
    [GUIDelegate]
    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
    }

    /// <summary>
    /// Deprecated
    /// </summary>
    /// <param name="product"></param>
    /// <param name="failureReason"></param>
    [GUIDelegate]
    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
    }
#endif

    public string GetLocalPrice(string product_id)
    {
#if IAP_BUILD
        if (m_StoreController == null)
        {
            //Debug.Log("IAP must be initialized before purchasing");
            return string.Empty;
        }

        var product = m_StoreController.products.WithID(product_id);
        if (product != null)
        {
            var price = product.metadata.localizedPrice;
            var currencyCode = product.metadata.isoCurrencyCode;

            NumberFormatInfo numCurrency = new CultureInfo(CultureInfo.CurrentCulture.Name).NumberFormat;

            numCurrency.CurrencySymbol = currencyCode;


            return price.ToString("C", numCurrency);// product.metadata.localizedPriceString;
        }

        return "$0.00";
#else
        return "$0.00";
#endif
    }
}