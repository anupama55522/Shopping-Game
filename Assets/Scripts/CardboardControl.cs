using UnityEngine;

public class CardboardControl : MonoBehaviour
{
    [Header("Assign Prefabs")]
    public GameObject closedBox;    
    public GameObject openedBox;   
    public Transform itemContainer;

    private bool isOpened = false;

    void Start()
    {
        Debug.Log("[CardboardControl] Start called on " + gameObject.name);

        if (closedBox == null || openedBox == null || itemContainer == null)
        {
            Debug.LogError("[CardboardControl] Assign all references in the Inspector!");
            return;
        }

        closedBox.SetActive(true);
        openedBox.SetActive(false);

        Debug.Log("[CardboardControl] Closed box active, opened box inactive");
    }
    public void OpenBox()
    {
        Debug.Log("[CardboardControl] OpenBox called on " + gameObject.name);

        if (isOpened)
        {
            Debug.Log("[CardboardControl] Box already opened");
            return;
        }

        if (closedBox == null || openedBox == null)
        {
            Debug.LogError("[CardboardControl] ClosedBox or OpenedBox is not assigned!");
            return;
        }

        closedBox.SetActive(false);
        openedBox.SetActive(true);
        isOpened = true;

        Debug.Log("[CardboardControl] Box successfully opened!");
    }
}
