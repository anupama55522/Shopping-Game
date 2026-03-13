using UnityEngine;

public class ItemPick : MonoBehaviour
{
    private bool isPicked = false;          // Is the player currently dragging this item?
    private Camera mainCamera;              // Reference to the main camera
    private Transform originalParent;       // To return item if placement is invalid
    private Vector3 offset;                 // Hover offset while dragging
    public float shelfSnapHeight = 0.1f;   // Height above shelf to place item

    void Start()
    {
        mainCamera = Camera.main;
        originalParent = transform.parent;
    }

    void OnMouseDown()
    {
        // Start picking up the item
        isPicked = true;
        originalParent = transform.parent;
        transform.SetParent(null); // Detach from box or shelf
        offset = Vector3.up * 0.5f; // Hover slightly above ground
    }

    void Update()
    {
        if (!isPicked || mainCamera == null) return;

        // Raycast from mouse to world
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            // Move the item while dragging
            transform.position = hit.point + offset;
        }

        // Drop the item on left click
        if (Input.GetMouseButtonDown(0))
        {
            isPicked = false;
            TryPlaceOnShelf();
        }
    }

    void TryPlaceOnShelf()
    {
        // Cast a ray again from mouse to world
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            // If the hit object is a shelf
            if (hit.collider.CompareTag("Shelf"))
            {
                // Snap item on top of shelf to avoid clipping
                Vector3 newPos = hit.point;
                newPos.y += shelfSnapHeight; // small Y offset
                transform.position = newPos;

                // Make the item a child of the shelf
                transform.SetParent(hit.collider.transform);

                // Add ShelfItem component if not already added
                if (GetComponent<ShelfItem>() == null)
                {
                    ShelfItem shelfItem = gameObject.AddComponent<ShelfItem>();
                    shelfItem.itemName = transform.name; // optional: name
                }

                Debug.Log("Item placed on shelf: " + transform.name);
            }
            else
            {
                // Not a shelf → return to original parent (box)
                transform.SetParent(originalParent);
                Debug.Log("Invalid placement. Returning item.");
            }
        }
        else
        {
            // No hit → return to original parent
            transform.SetParent(originalParent);
            Debug.Log("No surface detected. Returning item.");
        }
    }
}
