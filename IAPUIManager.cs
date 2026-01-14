using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

[System.Serializable]
public class IAPProduct
{
    public string productId;
    public string displayName;
    public string description;
    public Sprite icon;
}

public class IAPUIManager : MonoBehaviour
{
    public static IAPUIManager Instance { get; private set; }
    
    [SerializeField] private GameObject packPrefab;
    [SerializeField] private Transform spawnParent;
    [SerializeField] private IAPProduct[] iapProducts = new IAPProduct[5];
    
    [Header("Popups")]
    [SerializeField] private GameObject successPopup;
    [SerializeField] private TextMeshProUGUI successMessage;
    [SerializeField] private GameObject failedPopup;
    [SerializeField] private TextMeshProUGUI failedMessage;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeProducts();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        SetupPopups();
        SpawnPacks();
    }
    
    void InitializeProducts()
    {
        if (iapProducts?.Length < 5)
            iapProducts = new IAPProduct[5];
        
        if (string.IsNullOrEmpty(iapProducts[0]?.productId))
        {
            iapProducts[0] = new IAPProduct { productId = "com.fruitdrop.no_ads", displayName = "No Ads", description = "Remove advertisements" };
            iapProducts[1] = new IAPProduct { productId = "com.fruitdrop.coin_pack_1", displayName = "Coin Pack 1", description = "100 coins" };
            iapProducts[2] = new IAPProduct { productId = "com.fruitdrop.coin_pack_2", displayName = "Coin Pack 2", description = "500 coins" };
            iapProducts[3] = new IAPProduct { productId = "com.fruitdrop.coin_pack_3", displayName = "Coin Pack 3", description = "1000 coins" };
            iapProducts[4] = new IAPProduct { productId = "com.fruitdrop.booster_bundle", displayName = "Booster Bundle", description = "Premium boosters" };
        }
    }
    
    void SetupPopups()
    {
        successPopup?.SetActive(false);
        failedPopup?.SetActive(false);
    }
    
    void SpawnPacks()
    {
        if (!packPrefab || !spawnParent) return;
        
        foreach (var product in iapProducts)
        {
            if (product != null)
            {
                var pack = Instantiate(packPrefab, spawnParent);
                pack.GetComponent<PackController>()?.SetupPack(product);
            }
        }
    }
    
    public void ShowSuccessPopup(string message)
    {
        if (successMessage) successMessage.text = message;
        successPopup?.SetActive(true);
        StartCoroutine(AutoHide(successPopup, 3f));
    }
    
    public void ShowFailedPopup(string message)
    {
        if (failedMessage) failedMessage.text = message;
        failedPopup?.SetActive(true);
        StartCoroutine(AutoHide(failedPopup, 3f));
    }
    
    IEnumerator AutoHide(GameObject popup, float delay)
    {
        yield return new WaitForSeconds(delay);
        popup?.SetActive(false);
    }
}