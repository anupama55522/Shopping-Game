using UnityEngine;

public class AlwaysShowCursor : MonoBehaviour
{
    void Start()
    {
        // Make cursor visible and free every time scene starts
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        // In case other scripts hide it, force it to stay visible
        if (!Cursor.visible)
            Cursor.visible = true;

        if (Cursor.lockState != CursorLockMode.None)
            Cursor.lockState = CursorLockMode.None;
    }
}
