using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class Order : MonoBehaviour
{

    public TMP_InputField[] quantityInputs; 
    public TMP_Text[] itemNames;           
    public TMP_Text moneyText;             
    public ItemSpawn itemSpawner;           

   
    public int playerMoney = 500;           

    private static int orderCount = 0;
    private Color normalColor;

    
    private Dictionary<string, int> itemPrices = new Dictionary<string, int>()
    {
        { "Bread", 100 },
        { "Coco Cola", 150 }
    };

    void Start()
    {
        if (moneyText != null)
            normalColor = moneyText.color;

        UpdateMoneyDisplay();
    }

  
    public void OnOrderButtonClicked()
    {
        if (quantityInputs == null || itemNames == null || itemSpawner == null)
            return;

        bool anyOrderProcessed = false; 

        
        for (int i = 0; i < quantityInputs.Length; i++)
        {
            if (quantityInputs[i] != null)
                quantityInputs[i].ForceLabelUpdate();
        }

        for (int i = 0; i < quantityInputs.Length; i++)
        {
            if (quantityInputs[i] == null || itemNames[i] == null)
                continue;

            int qty = 0;
            if (int.TryParse(quantityInputs[i].text, out qty) && qty > 0)
            {
                string itemName = itemNames[i].text;

                if (itemPrices.ContainsKey(itemName))
                {
                    int pricePerItem = itemPrices[itemName];
                    int totalCost = pricePerItem * qty;

                    if (playerMoney >= totalCost)
                    {
                      
                        playerMoney -= totalCost;
                        UpdateMoneyDisplay();

                        Debug.Log($"Ordered: {itemName} x{qty} for {totalCost} coins");

                        Vector3 offset = new Vector3(orderCount * 1.5f, 0, 0);
                        itemSpawner.SpawnOrderWithOffset(itemName, qty, offset);

                        orderCount++;
                        anyOrderProcessed = true;
                        quantityInputs[i].text = "";
                    }
                    else
                    {
                      
                        Debug.Log("Not enough money to order " + itemName);
                        StartCoroutine(FlashRedEffect());
                    }
                }
                else
                {
                    Debug.LogWarning("No price found for item: " + itemName);
                }
            }
        }

       
        if (anyOrderProcessed)
            gameObject.SetActive(false);
    }

   
    void UpdateMoneyDisplay()
    {
        if (moneyText != null)
            moneyText.text = "Money: " + playerMoney;
    }

   
    IEnumerator FlashRedEffect()
    {
        if (moneyText == null) yield break;

        moneyText.color = Color.red;
        yield return new WaitForSeconds(0.3f);
        moneyText.color = normalColor;
    }
}
