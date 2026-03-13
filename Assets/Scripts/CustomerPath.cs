using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class CustomerPath : MonoBehaviour
{
    
    public NavMeshAgent agent;
    public Animator animator;
    public Transform[] waypoints;
    public float waitTimeAtShelf = 1f;
    public float patienceTime = 10f;
    public int itemsToPick = 2;
    public Canvas canvasPrefab;
    private Slider patienceSlider;
    private Canvas canvasInstance;

    void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (animator == null) animator = GetComponent<Animator>();
        SetupPatienceBar();
        StartCoroutine(CustomerRoutine());
    }

    void SetupPatienceBar()
    {
        if (canvasPrefab != null)
        {
            canvasInstance = Instantiate(canvasPrefab, transform);
            canvasInstance.transform.localPosition = new Vector3(0, 2.2f, 0);
            patienceSlider = canvasInstance.transform.Find("PatienceBar")?.GetComponent<Slider>();
            if (patienceSlider != null)
            {
                patienceSlider.maxValue = patienceTime;
                patienceSlider.value = patienceTime;
            }
            else
            {
                Debug.LogWarning("PatienceBar Slider not found in canvasPrefab!");
            }
        }
    }

    IEnumerator CustomerRoutine()
    {
        // Move to shelf
        yield return MoveToWaypoint(1);
        PickShelfItemsMultiple();
        animator.SetBool("isWalking", false);
        yield return new WaitForSeconds(waitTimeAtShelf);

        // Join counter queue and handle patience timer
        yield return StartCoroutine(JoinCounterQueue());

        // Exit shop
        yield return MoveToWaypoint(3);
        Destroy(gameObject, 1f);
    }

    IEnumerator MoveToWaypoint(int index)
    {
        if (waypoints == null || index >= waypoints.Length) yield break;

        agent.isStopped = false;
        agent.SetDestination(waypoints[index].position);
        animator.SetBool("isWalking", true);

        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance)
            yield return null;

        animator.SetBool("isWalking", false);
    }

    IEnumerator JoinCounterQueue()
    {
        float patienceTimer = patienceTime;
        bool atFront = false;

        CustomerQueueManager.Instance.JoinQueue(this);

        while (!atFront)
        {
            Vector3 targetPos = CustomerQueueManager.Instance.GetQueuePosition(this);
            agent.SetDestination(targetPos);
            animator.SetBool("isWalking", agent.velocity.magnitude > 0.1f);

            // Rotate towards counter
            Vector3 lookDir = CustomerQueueManager.Instance.counterPoint.position - transform.position;
            lookDir.y = 0;
            if (lookDir.sqrMagnitude > 0.1f)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 3f);
            }

            int pos = CustomerQueueManager.Instance.GetPositionInQueue(this);

            if (pos == 0 && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                atFront = true;
                animator.SetBool("isWalking", false);

                // Show billing panel when customer reaches front
                BillingManager.Instance?.ShowBillingPanel();

                // Start reducing patience
                while (patienceTimer > 0)
                {
                    patienceTimer -= Time.deltaTime;
                    if (patienceSlider != null)
                        patienceSlider.value = Mathf.Clamp(patienceTimer, 0, patienceTime);

                    yield return null;
                }

                CustomerQueueManager.Instance.LeaveQueue(this);
                Destroy(gameObject, 1f);
                yield break;
            }

            yield return null;
        }
    }

    void PickShelfItemsMultiple()
    {
        ShelfItem[] itemsOnShelves = FindObjectsByType<ShelfItem>(FindObjectsSortMode.None);
        List<ShelfItem> availableItems = new List<ShelfItem>();

        foreach (var item in itemsOnShelves)
        {
            if (item.isAvailable && item.canBePicked)
                availableItems.Add(item);
        }

        for (int i = 0; i < itemsToPick && availableItems.Count > 0; i++)
        {
            int index = Random.Range(0, availableItems.Count);
            ShelfItem pickedItem = availableItems[index];
            pickedItem.PickItem();

            BillingManager.Instance?.AddItemToBill(pickedItem);

            availableItems.RemoveAt(index);
        }
    }

    public void OnFootstep() { }
}
