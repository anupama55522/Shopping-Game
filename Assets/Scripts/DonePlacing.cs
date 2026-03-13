using UnityEngine;
using UnityEngine.UI;

public class DonePlacing : MonoBehaviour
{
    public Button donePlacingButton;
    public Button openShopButton;
    public GameObject[] placeableItems; // all items that can be dragged

    void Start()
    {
        openShopButton.gameObject.SetActive(false); // hide initially

        donePlacingButton.onClick.AddListener(OnDonePlacing);
    }

    void OnDonePlacing()
    {
        // Lock all items so player can't move them anymore
        foreach (GameObject item in placeableItems)
        {
            var shelfScript = item.GetComponent<PlaceShelf>();
            if (shelfScript != null)
                shelfScript.enabled = false; // disable dragging
        }

        // Show the Open Shop button
        openShopButton.gameObject.SetActive(true);

        // Optionally, hide DonePlacingButton
        donePlacingButton.gameObject.SetActive(false);

        Debug.Log("Items placed. Open Shop button is now active.");
    }
}
