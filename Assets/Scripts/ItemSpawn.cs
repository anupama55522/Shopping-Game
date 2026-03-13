using System.Collections.Generic;
using UnityEngine;

public class ItemSpawn : MonoBehaviour
{
    [System.Serializable]
    public class ItemModel
    {
        public string itemName;
        public GameObject modelPrefab;
    }
    
    public List<ItemModel> itemModels = new List<ItemModel>();
    
    public GameObject cardboardBoxPrefab;
    public Transform deliveryPoint;
   
    public float itemOffsetY = 0.02f;
    public float itemRandomRange = 0.15f;
    private int boxCount = 0;
    public void SpawnOrder(string itemName, int quantity)
    {
        SpawnOrderWithOffset(itemName, quantity, Vector3.zero);
    }
    public void SpawnOrderWithOffset(string itemName, int quantity, Vector3 offset)
    {
        if (cardboardBoxPrefab == null || deliveryPoint == null)
            return;
        Vector3 spawnPos = deliveryPoint.position + Vector3.up * 0.5f + offset;
        GameObject box = Instantiate(cardboardBoxPrefab, spawnPos, Quaternion.identity);
        CardboardControl controller = box.GetComponent<CardboardControl>();
        if (controller == null)
            return;

        GameObject modelPrefab = GetModelPrefab(itemName);
        if (modelPrefab == null)
            return;
        BoxCollider spawnVolume = null;
        if (controller.itemContainer != null)
        {
            spawnVolume = controller.itemContainer.GetComponent<BoxCollider>();
        }

        for (int i = 0; i < quantity; i++)
        {
            GameObject obj = Instantiate(modelPrefab,
                controller.itemContainer ? controller.itemContainer : box.transform);

            obj.transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            if (spawnVolume != null)
            {
                Vector3 center = spawnVolume.center;
                Vector3 size = spawnVolume.size;

                float x = Random.Range(-size.x * 0.5f, size.x * 0.5f) + center.x;
                float z = Random.Range(-size.z * 0.5f, size.z * 0.5f) + center.z;

                float itemLocalHeight = EstimateLocalHeight(obj);
                float bottomLocalY = center.y - size.y * 0.5f;
                float y = bottomLocalY + (itemLocalHeight * 0.5f) + 0.01f;

                obj.transform.localPosition = new Vector3(x, y, z);
            }
            else
            {
                float x = Random.Range(-itemRandomRange, itemRandomRange);
                float z = Random.Range(-itemRandomRange, itemRandomRange);
                obj.transform.localPosition = new Vector3(x, itemOffsetY, z);
            }
        }

        boxCount++;
    }

    GameObject GetModelPrefab(string name)
    {
        foreach (var m in itemModels)
            if (m.itemName == name)
                return m.modelPrefab;
        return null;
    }

    private float EstimateLocalHeight(GameObject obj)
    {
        Renderer r = obj.GetComponentInChildren<Renderer>();
        if (r == null) return 0.2f;

        float worldHeight = r.bounds.size.y;
        float lossyY = obj.transform.lossyScale.y;
        if (lossyY == 0) lossyY = 1f;
        return Mathf.Max(worldHeight / lossyY, 0.2f);
    }
}