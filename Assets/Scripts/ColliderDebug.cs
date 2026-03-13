using UnityEngine;
using UnityEngine.InputSystem;

public class ColliderDebug : MonoBehaviour
{
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log("Ray cast hit: " + hit.collider.name);
            }
            else
            {
                Debug.Log("Ray cast did not hit anything");
            }
        }
    }
}
