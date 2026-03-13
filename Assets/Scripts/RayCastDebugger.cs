using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastDebuggerNewInput : MonoBehaviour
{
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log("[RaycastDebugger] Hit: " + hit.collider.name);
            }
            else
            {
                Debug.Log("[RaycastDebugger] No hit detected.");
            }
        }
    }
}
