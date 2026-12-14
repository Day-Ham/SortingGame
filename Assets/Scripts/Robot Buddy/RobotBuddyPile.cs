using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class RobotBuddyPile : MonoBehaviour
{
    public enum DestinationType
    {
        None,
        Item,
        Pile
    }

    // Robot Buddy Components
    private NavMeshAgent agent;
    private RobotAudio robotAudio;

    [Header("Pick Up")]
    public Transform holdPoint;
    [SerializeField] private float pickupSpeed;

    [Header("Target Pile")]
    [Tooltip("How far the pile is in front of shelf")]
    [SerializeField] private float distanceFromShelfFront;
    [Tooltip("Acceptable item distance from the pile")]
    [SerializeField] private float validPileDistance;
    private Vector3 pilePosition;
    [SerializeField] private bool pileFound;

    [Header("Target Item")]
    [SerializeField] private List<Item> foundItems = new List<Item>();
    public Item targetItem; /*{ get; private set; }*/
    [SerializeField] private Item heldItem;

    [Header("Target Destination")]
    [SerializeField] private DestinationType destinationType;
    public Vector3 targetDestination;

    [Header("State")]
    [SerializeField] private bool isPickingUp;
    [SerializeField] private bool isChasingStolenItem;
    [SerializeField] private bool isRoaming;
    public bool isResetting;

    [Header("Random Roaming")]
    [SerializeField] private float roamWaitTimeMax = 5f;
    [SerializeField] private float roamWaitTimeMin = 2f;
    private float roamWaitTime;
    private float roamTimer;
    public List<Transform> patrolPoints;

    private ItemSpawner itemSpawner;
    private PlayerInteraction player;

    [Header("Tractor Beam")]
    public GameObject tractorBeamObject;
    [SerializeField] private Renderer tractorBeamRenderer;
    [SerializeField] private string beamIntensityProperty = "_BeamIntensity";
    private Material beamMaterial;

    private void Awake()
    {
        itemSpawner = FindAnyObjectByType<ItemSpawner>();
        player = FindAnyObjectByType<PlayerInteraction>();
        destinationType = DestinationType.None;
    }

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        robotAudio = GetComponent<RobotAudio>();

        if (tractorBeamRenderer != null)
        {
            beamMaterial = tractorBeamRenderer.material;
        }
    }

    private void Update()
    {     
        if (isResetting)
        {
            StartCoroutine(ResetRobotBuddy());
            return;
        }

        if (targetItem != null && targetItem.HeldBy == player.transform && !isChasingStolenItem) // if target item is stolen by player
        {
            Debug.Log($"Robot lost {targetItem.name} to another holder. Initiating chase!");
            isChasingStolenItem = true;

            if(SteamManager.instance != null)
                SteamManager.instance.StealFromRobotBuddy();
            
            ResetToPickUp();
        }
        else if (targetItem != null && targetItem.HeldBy != transform && targetItem.HeldBy != player.transform && targetItem.HeldBy != null && isChasingStolenItem) // if stolen target item is held by a shelf, stop chasing
        {
            isChasingStolenItem = false;
            CancelPickup();
        }

        if (targetItem == null)
        {
            if (heldItem == null)
            {
                isChasingStolenItem = false;
                FindItemAndPile();

                if (targetItem == null || !pileFound)
                {
                    if (!isRoaming)
                    {
                        StartRoaming();
                    }
                    
                    if (agent.isOnNavMesh && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
                    {
                        roamTimer += Time.deltaTime;
                        
                        if (roamTimer >= roamWaitTime)
                        {
                            ChooseNextPatrolPoint();
                            roamTimer = 0f;
                            roamWaitTime = Random.Range(roamWaitTimeMin, roamWaitTimeMax);
                        }
                    }
                    return;
                }
                else
                {
                    targetDestination = targetItem.transform.position;
                    destinationType = DestinationType.Item;
                }
            }
            return;
        }

        if (isRoaming)
        {
            isRoaming = false;
            roamTimer = 0f;
            roamWaitTime = 0;

            if (agent.isOnNavMesh)
                agent.ResetPath();
        }

        if (isChasingStolenItem)
        {
            targetDestination = targetItem.transform.position;
        }

        if (isPickingUp)
        {
            if (heldItem == null)
            {
                CancelPickup();
                return;
            }

            PickupLerp();
            return;
        }

        if (destinationType != DestinationType.None)
        {
            MoveToTargetDestination();

            Debug.Log("Moving to destination");
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                Debug.Log("Arrived at destination");
                switch (destinationType)
                {
                    case DestinationType.Item:
                        Debug.Log("Calling try pick up");
                        TryPickup(targetItem);
                        break;

                    case DestinationType.Pile:
                        DropItem();
                        break;
                }
            }
        }
    }

    private void FindItems()
    {
        if (heldItem != null || targetItem != null) return;

        foundItems.Clear();

        Item[] allItems = FindObjectsByType<Item>();
        RobotBuddyPile[] allBuddies = FindObjectsByType<RobotBuddyPile>();

        foreach (Item item in allItems)
        {
            if (item == null) continue;
            if (item.IsHeld) continue;
            if (!item.GetComponent<Rigidbody>().isKinematic) continue;
            if (item.GetComponentInParent<ItemChecker>()) continue;

            bool isTargetedByAnotherRobot = false;
            foreach (RobotBuddyPile buddy in allBuddies)
            {
                if (buddy != this && buddy.targetItem == item)
                {
                    isTargetedByAnotherRobot = true;
                    break;
                }
            }

            if (isTargetedByAnotherRobot) continue;

            ItemSpawner spawner = item.GetComponentInParent<ItemSpawner>();
            if (spawner == null) continue;

            foundItems.Add(item);
        }
    }

    private void FindPiles()
    {
        //arrange shelves based on number of children, makes sure to choose shelf with the most same item 
        ItemChecker[] shelves = FindObjectsByType<ItemChecker>()
            .OrderByDescending(shelf => shelf.heldItems.Count)
            .ToArray();

        foreach (ItemChecker shelf in shelves)
        {
            Vector3 pilePos = new Vector3();
            pileFound = false; 

            if (shelf.IsItemValid(targetItem))
            {
                pilePos = shelf.transform.position + (shelf.transform.forward * distanceFromShelfFront);
              
                //check if targetItem is already near pileLocation
                if(Vector3.Distance(pilePos, targetItem.transform.position) > validPileDistance)
                {
                    // target item is not part of the pile, set pilePosition
                    float x = Random.Range(-validPileDistance*0.4f, validPileDistance * 0.4f);
                    float z = Random.Range(-validPileDistance * 0.4f, validPileDistance * 0.4f);
                    pilePosition = new Vector3(pilePos.x + x, pilePos.y, pilePos.z + z);
                    pileFound = true;
                }
                else
                {
                    // target item is already part of the pile
                    targetItem = null;
                    pilePosition = new Vector3();
                }
                break;
            }
        }
    }

    private void FindItemAndPile()
    {
        while (targetItem == null && !pileFound)
        {
            FindItems();
            if (foundItems.Count == 0)
            {
                targetItem = null;
                break;
            }

            targetItem = foundItems[Random.Range(0, foundItems.Count)];

            FindPiles();
            if (!pileFound)
            {
                break;
            }
        }
    }

    private void MoveToTargetDestination()
    {
        if (!agent.isOnNavMesh) return;

        Vector3 targetDestinationXZ = new Vector3(targetDestination.x, transform.position.y, targetDestination.z);
        agent.SetDestination(targetDestinationXZ);

    }

    private void TryPickup(Item item)
    {
        Debug.Log("Robot buddy is trying to pick up item");
        if (item == null) return;

        if (targetItem != null && targetItem.HeldBy == player.transform)
        {
            player.RemoveItemFromPlayer(targetItem.gameObject);
        }

        Rigidbody rb = item.GetComponent<Rigidbody>();
        if (rb == null) return;

        heldItem = item;

        item.Held(true, transform);
        item.WakeSurroundingItems();
        rb.isKinematic = true;

        robotAudio.PlayPickupSound();
        Debug.Log($" Robot picked up {item.name}. HeldBy = {item.HeldBy.name}");

        isPickingUp = true;
        isChasingStolenItem = false;
        SetTractorBeamActive(true);

        if (agent.isOnNavMesh)
            agent.ResetPath();
    }

    private void PickupLerp()
    {
        if (heldItem == null)
        {
            CancelPickup();
            return;
        }

        heldItem.gameObject.SetActive(true);
        Transform obj = heldItem.transform;

        obj.position = Vector3.Lerp(obj.position, holdPoint.position, pickupSpeed * Time.deltaTime);
        bool distanceCheck = Vector3.Distance(obj.position, holdPoint.position) < 0.01f;
        
        bool rotationCheck;
        if (targetItem.Data.type == ItemType.RackTools)
        {
            obj.rotation = Quaternion.Lerp(obj.rotation, holdPoint.rotation * Quaternion.Euler(90, 0, 0), pickupSpeed * Time.deltaTime);
            rotationCheck = Quaternion.Angle(obj.rotation, holdPoint.rotation * Quaternion.Euler(90, 0, 0)) < 1;
        }
        else
        {
            obj.rotation = Quaternion.Lerp(obj.rotation, holdPoint.rotation, pickupSpeed * Time.deltaTime);
            rotationCheck = Quaternion.Angle(obj.rotation, holdPoint.rotation) < 1f;
        }

        if (distanceCheck && rotationCheck)
        {
            obj.SetParent(holdPoint, true);

            obj.localPosition = Vector3.zero;

            if (targetItem.Data.type == ItemType.RackTools)
            {
                obj.localRotation = Quaternion.identity * Quaternion.Euler(90, 0, 0);
            }
            else
            {
                obj.localRotation = Quaternion.identity;
            }

            isPickingUp = false;
            destinationType = DestinationType.Pile;

            Debug.Log($"Robot is now holding {obj.name}");
            
            // set next destination to pile position
            targetDestination = pilePosition;
        }
    }

    private void DropItem()
    {
        if (heldItem != null)
        {
            heldItem.transform.SetParent(itemSpawner != null ? itemSpawner.transform : null);

            Rigidbody rb = heldItem.GetComponent<Rigidbody>();
            if (rb != null)
                rb.isKinematic = false;
        }

        CancelPickup();
    }

    private void CancelPickup()
    {
        if (targetItem != null)
        {
            if (targetItem.HeldBy == transform || (targetItem.HeldBy != player.transform && targetItem.HeldBy != null))
            {
                targetItem.Held(false);
                targetItem = null;
            }
        }

        isPickingUp = false;
        isResetting = false;
        destinationType = DestinationType.None;
        pileFound = false;

        SetTractorBeamActive(false);

        heldItem = null;
    }

    private void ResetToPickUp()
    {
        if (targetItem == null) return;
       
        targetDestination = targetItem.transform.position;

        isPickingUp = false;
        destinationType = DestinationType.Item;

        SetTractorBeamActive(false);

        if (heldItem != null)
        {
            heldItem.transform.SetParent(null);
            heldItem = null;
        }

        if (agent != null && agent.isOnNavMesh)
            agent.ResetPath();

        Debug.Log("robot was reset to chase after item");
    }

    private void StartRoaming()
    {
        if (isRoaming) return;

        isRoaming = true;
        roamTimer = 0f;
        roamWaitTime = Random.Range(roamWaitTimeMin, roamWaitTimeMax);

        if (agent.isOnNavMesh)
            agent.ResetPath();

        ChooseNextPatrolPoint();
    }

    private void ChooseNextPatrolPoint()
    {
        if (patrolPoints == null || patrolPoints.Count == 0)
        {
            Debug.LogWarning("No patrol points assigned!");
            return;
        }
        int patrolIndex = Random.Range(0, patrolPoints.Count);
        agent.SetDestination(patrolPoints[patrolIndex].position);
    }

    private IEnumerator ResetRobotBuddy()
    {
        DropItem();

        yield return new WaitUntil(() => !isResetting);

        Destroy(gameObject);
    }

    public void CleanAndReorganize()
    {
        Debug.Log($"{name} has {holdPoint.transform.childCount} items before cleaning.");
        heldItem = null;
        targetItem = null;

        if (holdPoint.childCount == 0)
        {
            CancelPickup();
            return;
        }

        Item item = holdPoint.GetChild(0).GetComponent<Item>();

        if (item != null)
        {
            targetItem = item;
            heldItem = targetItem;
            item.Held(true, transform);

            destinationType = DestinationType.Pile;
            Rigidbody rb = targetItem.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.isKinematic = true;
            }

            heldItem.transform.localPosition = Vector3.zero;

            if (targetItem.Data.type == ItemType.RackTools)
            {
                heldItem.transform.localRotation = Quaternion.identity * Quaternion.Euler(90, 0, 0);
            }
            else
            {
                heldItem.transform.localRotation = Quaternion.identity;
            }

            SetTractorBeamActive(true);
        }
        else
        {
            CancelPickup();
        }
    }

    private void SetTractorBeamActive(bool active)
    {
        if (tractorBeamObject != null)
        {
            tractorBeamObject.SetActive(active);
        }

        if (beamMaterial != null && beamMaterial.HasProperty(beamIntensityProperty))
        {
            beamMaterial.SetFloat(beamIntensityProperty, active ? 1f : 0f);
        }
    }
}