using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Purchasing;
using TMPro;

public class PackController : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private CodelessIAPButton iapButton;
    
    private int retryCount;
    private const int MAX_RETRIES = 3;
    
    void Awake()
    {
        if (!iconImage) iconImage = GetComponentInChildren<Image>();
        if (!nameText) nameText = transform.Find("Name")?.GetComponent<TextMeshProUGUI>();
        if (!descriptionText) descriptionText = transform.Find("Description")?.GetComponent<TextMeshProUGUI>();
        if (!priceText) priceText = transform.Find("Price")?.GetComponent<TextMeshProUGUI>();
        if (!iapButton) iapButton = GetComponentInChildren<CodelessIAPButton>();
    }
    
    void Start()
    {
        if (iapButton && !string.IsNullOrEmpty(iapButton.productId))
            UpdatePrice();
    }
    
    void OnDestroy() => CancelInvoke();
    
    void UpdatePrice()
    {
        if (!priceText || !iapButton) return;
        
        if (CodelessIAPStoreListener.Instance == null)
        {
            priceText.text = "Loading...";
            return;
        }
        
        var product = CodelessIAPStoreListener.Instance.GetProduct(iapButton.productId);
        if (product != null)
        {
            priceText.text = product.metadata.localizedPriceString;
            retryCount = 0;
        }
        else if (retryCount++ < MAX_RETRIES)
        {
            priceText.text = "Loading...";
            Invoke(nameof(UpdatePrice), 1f);
        }
        else
        {
            priceText.text = "N/A";
        }
    }
    
    public void SetupPack(IAPProduct product)
    {
        if (iconImage && product.icon) iconImage.sprite = product.icon;
        if (nameText) nameText.text = product.displayName;
        if (descriptionText) descriptionText.text = product.description;
        
        if (iapButton)
        {
            iapButton.productId = product.productId;
            
            iapButton.onProductFetched?.RemoveAllListeners();
            iapButton.onProductFetched?.AddListener(p => {
                if (priceText) priceText.text = p.metadata.localizedPriceString;
            });
            
            if (!iapButton.button)
                iapButton.button = iapButton.GetComponent<Button>() ?? iapButton.GetComponentInChildren<Button>();
                
            UpdatePrice();
        }
    }
}