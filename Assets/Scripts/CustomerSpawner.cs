using UnityEngine;
using System.Collections;

public class CustomerSpawner : MonoBehaviour
{
    [Header("Customer Settings")]
    public GameObject[] customerPrefabs;
    public Transform spawnPoint;
    public float spawnDelay = 3f;       
    public int totalCustomers = 3;     

    [Header("Waypoints")]
    public Transform entrancePoint;
    public Transform shelfPoint;
    public Transform counterPoint;
    public Transform exitPoint;

    private bool shopOpened = false;

    
    public void OpenShop()
    {
        if (!shopOpened)
        {
            shopOpened = true;
            StartCoroutine(SpawnCustomers());
        }
    }

    private IEnumerator SpawnCustomers()
    {
        for (int i = 0; i < totalCustomers; i++)
        {
            GameObject customerPrefab = customerPrefabs[Random.Range(0, customerPrefabs.Length)];
            GameObject customer = Instantiate(customerPrefab, spawnPoint.position, spawnPoint.rotation);

            
            CustomerPath path = customer.GetComponent<CustomerPath>();
            if (path != null)
            {
                path.waypoints = new Transform[4];
                path.waypoints[0] = entrancePoint;
                path.waypoints[1] = shelfPoint;
                path.waypoints[2] = counterPoint;
                path.waypoints[3] = exitPoint;
            }

            customer.transform.parent = null; 
            yield return new WaitForSeconds(spawnDelay);
        }
    }
}
