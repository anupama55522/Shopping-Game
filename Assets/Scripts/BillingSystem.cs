using UnityEngine;
using UnityEngine.UI;

public class BillingManager : MonoBehaviour
{
    public static BillingManager Instance;

    [Header("UI References (Assign in Inspector)")]
    public Canvas canvas;              
    public GameObject billingPanel;    
    public GameObject billingItemPrefab;

    private void Awake()
    {
        Debug.Log("BillingManager Awake");

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (canvas == null)
        {
            canvas = FindFirstObjectByType<Canvas>();
            Debug.Log(canvas != null ? "Canvas found automatically." : "Canvas not found!");
        }
        if (billingPanel == null && canvas != null)
        {
            Transform panelTransform = canvas.transform.Find("BillingPanel");
            billingPanel = panelTransform != null ? panelTransform.gameObject : null;
            Debug.Log(billingPanel != null ? "BillingPanel found automatically." : "BillingPanel not found!");
        }
        if (billingPanel != null)
        {
            billingPanel.SetActive(false);
            Debug.Log("BillingPanel hidden at start.");
        }
        else
        {
            Debug.LogWarning("BillingPanel is still null!");
        }
    }
    public void ShowBillingPanel()
    {
        if (billingPanel != null)
        {
            billingPanel.SetActive(true);
            Debug.Log("BillingPanel shown!");
        }
        else
        {
            Debug.LogWarning("ShowBillingPanel called but billingPanel is null!");
        }
    }
    public void AddItemToBill(ShelfItem shelfItem)
    {
        if (billingItemPrefab == null || billingPanel == null)
        {
            Debug.LogWarning("Cannot add item: prefab or panel is null!");
            return;
        }

        GameObject uiItem = Instantiate(billingItemPrefab, billingPanel.transform);
        Image img = uiItem.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = shelfItem.itemSprite;
            Debug.Log($"Added item to billing panel: {shelfItem.itemName}");
        }
    }
}
