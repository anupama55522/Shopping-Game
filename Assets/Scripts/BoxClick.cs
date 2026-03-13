using UnityEngine;
using UnityEngine.InputSystem;

public class BoxClick : MonoBehaviour
{
    private Camera mainCamera;
    void Awake()
    {
        mainCamera = GetComponentInChildren<Camera>();
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null)
            Debug.LogError("BoxClick: No camera found. Please assign manually.");
    }
    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Debug.Log("[BoxClick] Raycast hit: " + hit.collider.name);

                CardboardControl cardboard = hit.collider.GetComponentInParent<CardboardControl>();
                if (cardboard != null)
                {
                    Debug.Log("[BoxClick] Click detected on " + hit.collider.name);
                    cardboard.OpenBox();
                }
            }
        }
    }
}
