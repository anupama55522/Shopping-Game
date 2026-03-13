using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerRotation : MonoBehaviour
{
    public float rotationSpeed = 100f;

    void Update()
    {
        // Prevent rotation if UI element is clicked
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // Rotate left/right around Y axis (turn body)
        if (keyboard.qKey.isPressed)
        {
            transform.Rotate(Vector3.up, -rotationSpeed * Time.deltaTime, Space.Self);
        }

        if (keyboard.eKey.isPressed)
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
        }

        // Optional: Tilt up/down with R/F (like looking up or down)
        if (keyboard.rKey.isPressed)
        {
            transform.Rotate(Vector3.right, -rotationSpeed * Time.deltaTime, Space.Self);
        }

        if (keyboard.fKey.isPressed)
        {
            transform.Rotate(Vector3.right, rotationSpeed * Time.deltaTime, Space.Self);
        }
    }
}
