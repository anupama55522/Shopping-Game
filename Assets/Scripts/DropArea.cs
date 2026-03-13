using UnityEngine;
using UnityEngine.UI;

public class DropArea : MonoBehaviour
{
    [Header("")]
    public Image backgroundImage;
    public void OnItemDropped(DraggableUIItem item)
    {
        item.transform.SetParent(transform);
        RectTransform itemRect = item.GetComponent<RectTransform>();
        itemRect.anchoredPosition = Vector2.zero;
        if (backgroundImage != null)
            backgroundImage.color = Color.green;
        Debug.Log($"{item.name} dropped into {name}!");
    }
}
