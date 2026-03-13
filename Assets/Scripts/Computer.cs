using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class Computer : MonoBehaviour
{
    public GameObject orderPanel;
    public Camera mainCamera;

    void Start()
    {
        // Ensure main camera is assigned
        if (mainCamera == null)
            mainCamera = Camera.main;

        // Always show cursor and keep it unlocked
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        // Handle left mouse click
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Ignore clicks over UI elements
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                // If player clicks on the computer, open the order panel
                if (hit.transform == transform)
                {
                    if (orderPanel != null)
                        orderPanel.SetActive(true);
                }
                // If player clicks elsewhere, close the order panel
                else if (orderPanel != null && orderPanel.activeSelf)
                {
                    orderPanel.SetActive(false);
                }
            }
            // If nothing is hit, also close the order panel
            else if (orderPanel != null && orderPanel.activeSelf)
            {
                orderPanel.SetActive(false);
            }
        }

        // Optional: Press ESC key to close the order panel
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (orderPanel != null && orderPanel.activeSelf)
                orderPanel.SetActive(false);
        }

        // Always keep the cursor visible and unlocked
        if (!Cursor.visible)
            Cursor.visible = true;

        if (Cursor.lockState != CursorLockMode.None)
            Cursor.lockState = CursorLockMode.None;
    }
}
