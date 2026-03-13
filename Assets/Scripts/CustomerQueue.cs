using UnityEngine;
using System.Collections.Generic;

public class CustomerQueueManager : MonoBehaviour
{
    public static CustomerQueueManager Instance;

    [Header("Queue Settings")]
    public Transform counterPoint; 
    public float spacing = 1.5f;    

    private Queue<CustomerPath> queue = new Queue<CustomerPath>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void JoinQueue(CustomerPath customer)
    {
        if (!queue.Contains(customer))
            queue.Enqueue(customer);
    }

    public int GetPositionInQueue(CustomerPath customer)
    {
        int index = 0;
        foreach (var c in queue)
        {
            if (c == customer)
                return index;
            index++;
        }
        return -1;
    }

    public Vector3 GetQueuePosition(CustomerPath customer)
    {
        int index = GetPositionInQueue(customer);
        return counterPoint.position - counterPoint.forward * (index * spacing);
    }

    public void LeaveQueue(CustomerPath customer)
    {
        if (queue.Contains(customer))
        {
            Queue<CustomerPath> newQueue = new Queue<CustomerPath>();
            foreach (var c in queue)
            {
                if (c != customer)
                    newQueue.Enqueue(c);
            }
            queue = newQueue;
        }
    }
}
