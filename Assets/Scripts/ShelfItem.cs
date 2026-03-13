using UnityEngine;

public class ShelfItem : MonoBehaviour
{
    public string itemName;
    public int price; 
    public bool isAvailable = true; 
    public bool canBePicked = true; 
    public Sprite itemSprite; 
    public void PickItem()
    {
        if (isAvailable && canBePicked)
        {
            isAvailable = false;
            gameObject.SetActive(false); 
            Debug.Log($"{itemName} picked by customer!");
        }
    }
}
