using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Security;
using System.Collections.Generic;
using System;

[System.Serializable]
public class IAPReward
{
    public string productId;
    public int coinAmount;
    public bool removeAds;
    public bool unlockPremium;
    public string successMessage;
}

public class IAPManager : IAPListener
{
    public static IAPManager Instance { get; private set; }
    
    [SerializeField] private IAPReward[] rewards = {
        new IAPReward { productId = "com.fruitdrop.no_ads", removeAds = true, successMessage = "Ads Removed!" },
        new IAPReward { productId = "com.fruitdrop.coin_pack_1", coinAmount = 100, successMessage = "100 Coins Added!" },
        new IAPReward { productId = "com.fruitdrop.coin_pack_2", coinAmount = 500, successMessage = "500 Coins Added!" },
        new IAPReward { productId = "com.fruitdrop.coin_pack_3", coinAmount = 1000, successMessage = "1000 Coins Added!" },
        new IAPReward { productId = "com.fruitdrop.booster_bundle", unlockPremium = true, successMessage = "Booster Bundle Unlocked!" }
    };
    
    private Dictionary<string, IAPReward> rewardLookup;
    private CrossPlatformValidator validator;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeLookup();
            InitializeValidator();
            RegisterListener();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void RegisterListener()
    {
        if (CodelessIAPStoreListener.Instance != null)
        {
            CodelessIAPStoreListener.Instance.AddListener(this);
            Debug.Log("IAPManager registered as listener");
        }
        else
        {
            Invoke(nameof(RegisterListener), 0.5f);
        }
    }

    void InitializeValidator()
    {
        #if !UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS || UNITY_STANDALONE_OSX)
        validator = new CrossPlatformValidator(GooglePlayTangle.Data(), AppleTangle.Data(), Application.identifier);
        #endif
    }
    
    void InitializeLookup()
    {
        rewardLookup = new Dictionary<string, IAPReward>();
        foreach (var reward in rewards)
            rewardLookup[reward.productId] = reward;
    }

    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        Debug.Log("IAP Initialized");
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
        Debug.LogError($"IAP Initialization failed: {error}");
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        Debug.LogError($"IAP Initialization failed: {error} - {message}");
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        var product = args.purchasedProduct;
        string productId = product.definition.id;
        string receipt = product.receipt;
        
        Debug.Log($"[IAPManager] ProcessPurchase called for: {productId}, receipt length: {receipt?.Length ?? 0}");
        
        if (!string.IsNullOrEmpty(receipt))
        {
            #if !UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS || UNITY_STANDALONE_OSX)
            try
            {
                var result = validator.Validate(receipt);
                Debug.Log("Receipt is valid");
            }
            catch (IAPSecurityException ex)
            {
                Debug.LogError($"Invalid receipt: {ex.Message}");
                IAPUIManager.Instance?.ShowFailedPopup("Invalid Purchase (Security Check Failed)");
                return PurchaseProcessingResult.Complete;
            }
            #endif
        }
        else
        {
            Debug.LogWarning("Receipt is empty (normal in Editor)");
        }

        if (rewardLookup.TryGetValue(productId, out IAPReward reward))
        {
            Debug.Log($"Applying reward for {productId}");
            ApplyReward(reward);
            SaveReceipt(productId, receipt);
        }
        else
        {
            Debug.LogWarning($"No reward found for product: {productId}");
        }
        
        return PurchaseProcessingResult.Complete;
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        Debug.Log($"Purchase failed: {failureReason}");
        IAPUIManager.Instance?.ShowFailedPopup($"Purchase failed: {failureReason}");
    }
    
    void ApplyReward(IAPReward reward)
    {
        if (reward.coinAmount > 0)
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins", 0) + reward.coinAmount);
            
        if (reward.removeAds)
            PlayerPrefs.SetInt("AdsRemoved", 1);
            
        if (reward.unlockPremium)
            PlayerPrefs.SetInt("PremiumPack", 1);
            
        PlayerPrefs.Save();
        IAPUIManager.Instance?.ShowSuccessPopup(reward.successMessage);
    }
    
    void SaveReceipt(string productId, string receipt)
    {
        if (!string.IsNullOrEmpty(receipt))
            PlayerPrefs.SetString($"Receipt_{productId}", receipt);
    }
    
    public string GetReceipt(string productId) => PlayerPrefs.GetString($"Receipt_{productId}", "");
}