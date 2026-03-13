using UnityEngine;
using UnityEngine.InputSystem;

public class PlaceShelf : MonoBehaviour
{
    private bool isDragging = false;
    private Vector3 offset;
    private Camera mainCamera;

    void Start()
    {
        
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        
        Vector3 mousePos = Mouse.current.position.ReadValue();
        mousePos.z = mainCamera.WorldToScreenPoint(transform.position).z;

        
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    isDragging = true;
                    offset = transform.position - mainCamera.ScreenToWorldPoint(mousePos);
                }
            }
        }

        
        if (Mouse.current.leftButton.isPressed && isDragging)
        {
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(mousePos) + offset;
            transform.position = worldPos;
        }


        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Shelf"))
        {
            transform.position = other.transform.position + Vector3.up * 0.1f;
            Debug.Log(gameObject.name + " placed on shelf!");
        }
    }
}
