using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemChecker : MonoBehaviour
{
    [Header("Info")]
    [SerializeField] private ItemType itemType;
    [SerializeField] private ShelfType shelfType;
    [SerializeField] private BoxCollider shelfArea;
    private List<Vector3> shelfPositions = new List<Vector3>();

    [Header("Items")]
    public List<Item> heldItems = new List<Item>();
    [SerializeField] private string displayName;
    public Item currentItem /*{ get; private set; }*/;
    [SerializeField] private int maxItems;
    [SerializeField] private Vector3 orientation;

    [Header("UI")]
    [SerializeField] private TMP_Text displayNameTxt;
    [SerializeField] private Renderer background;
    [SerializeField] private Color incompleteColor;
    [SerializeField] private Color completeColor;

    [Header("Player")]
    PlayerInteraction player;

    [Header("Item Spawner")]
    ItemSpawner spawner;

    [Header("Currency Manager")]
    CurrencyAndShelvedCountManager currencyAndShelvedManager;

    [Header("Placing Parameters")]
    public float initialMoveSpeed = 30f;
    public float moveSpeed = 30f;
    public bool isPlacingItem;

    [Header("Completion Hop")]
    [Range(0f, .25f)]
    [SerializeField] private float percentage = .25f;

    [Header("Completion FX")]
    [SerializeField] private ParticleSystem completeParticles;

    //[Header("Robot Buddy")]
    //public bool isAssignedToBuddy;
    //public List<RobotBuddy> robotList;

    private GameUIManager ui;

    [Header("Text Scramble")]
    [SerializeField] private float scrambleDuration = 1.5f;
    [SerializeField] private float scrambleInterval = 0.05f;
    [SerializeField] private int maxDisplayCharacters = 40;
    [SerializeField] private int scrambleCharacterCount = 25;

    private const string scrambleCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private bool isFirstItemPlacement;
    private Coroutine scrambleCoroutine;

    private void Awake()
    {
        if (background != null)
            background.gameObject.SetActive(false);

        player = FindAnyObjectByType<PlayerInteraction>();
       
        if (player == null)
            Debug.Log("Player is not found");

        spawner = FindAnyObjectByType<ItemSpawner>();
        if (spawner == null)
            Debug.Log("Item Spawner is not found");

        currencyAndShelvedManager = FindAnyObjectByType<CurrencyAndShelvedCountManager>();
        if (currencyAndShelvedManager == null)
            Debug.Log("Currency Manager is not found");

        ui = FindAnyObjectByType<GameUIManager>();
    }
    private void Start()
    {
        moveSpeed = initialMoveSpeed;
    }

    private void Update()
    {
        if (isPlacingItem)
        {
            MoveToPlaceItem();
        }
    }

    public bool IsItemValid(Item item = null)
    {
        //is the item valid?

        if (item == null)
        {
            if (player.heldObject == null) return false;

            item = player.heldObject.GetComponent<Item>();
        }

        if (item == null)
        {
            Debug.Log("Held item does not have the Item script attached");
            return false;
        }
        
        //is the item type the same as the container type?
        if (item.Data.type != itemType)
        {
            Debug.Log("Held item not same type as container type");
            return false;
        }

        //is the container has items
        if (heldItems.Count > 0)
        {
            //check if container display name is the same as held item display name
            if (item.Data.displayName == displayName)
            {
                return true;
            }
        }
        else if (heldItems.Count == 0)
        {
            return true;
        }
        return false;
    }

    private void ComputeItemPlacements()
    {
        // Item Data
        orientation = currentItem.Data.preferredOrientation; 
        
        int rows = currentItem.Data.rows;
        int cols = currentItem.Data.columns;
        Vector3 spacing = currentItem.Data.spacing;

        BoxCollider box = shelfArea as BoxCollider;
        Vector3 localCenter = box != null ? box.center : Vector3.zero;
        Vector3 localSize = box != null ? box.size : shelfArea.bounds.size;

        Vector3 localBotCenter = new Vector3(localCenter.x, localCenter.y - (localSize.y / 2f), localCenter.z);
        Vector3 localBackCenter = new Vector3(localCenter.x, localCenter.y, localCenter.z - (localSize.z / 2f));

        var offsets = GetMeshOffsets(currentItem);

        float bottomOffset = offsets.bottomOffset;
        float backOffset = offsets.backOffset;

        //Computation of placements
        for (int k = 0; k < maxItems; k++)
        {
            int r = 0;
            int c = 0;

            float x = 0;
            float y = 0;
            float z = 0;

            if (shelfType == ShelfType.Horizontal)
            {
                c = cols - 1 - (k % cols);
                r = k / cols;

                float width = (cols - 1) * spacing.x;
                float length = (rows - 1) * spacing.z;

                x = (localBotCenter.x - (width / 2)) + (spacing.x * c);
                z = (localBotCenter.z - (length / 2)) + (spacing.z * r);
                y = localBotCenter.y - bottomOffset;
            }
            else if (shelfType == ShelfType.Vertical)
            {
                c = cols - 1 - (k % cols);
                r = k / cols;

                float width = (cols - 1) * spacing.x;
                float height = rows * spacing.z;

                x = (localBackCenter.x - (width / 2)) + (spacing.x * c);
                y = (localBackCenter.y + (height / 2)) - (spacing.z * r);
                z = localBackCenter.z - backOffset;
            }
            else if (shelfType == ShelfType.Slanted)
            {
                r = (rows - 1) - (k / cols);
                c = cols - 1 - (k % cols);

                float width = (cols - 1) * spacing.x;
                float length = (rows - 1) * spacing.z;

                x = (localBotCenter.x - (width / 2)) + (spacing.x * c);
                y = localBotCenter.y - bottomOffset + (spacing.y * r);
                z = (localBotCenter.z + (length / 2)) - (spacing.z * r);
            }

            if (currentItem.Data.isWindowed)
            {
                x += (r % 2 == 0) ? spacing.x / 4f : -spacing.x / 4f;
            }

            Vector3 localTargetPoint = new Vector3(x, y, z);
            shelfPositions.Add(localTargetPoint);
        }
    }

    private (float bottomOffset, float backOffset) GetMeshOffsets(Item item)
    {
        MeshFilter meshFilter = item.GetComponent<MeshFilter>();

        if (meshFilter == null || meshFilter.sharedMesh == null)
        {
            Debug.LogWarning($"No MeshCollider or mesh found on {item.name}.");
            return (item.GetComponent<Collider>().bounds.size.y, item.GetComponent<Collider>().bounds.size.z);
        }

        Bounds meshBounds = meshFilter.sharedMesh.bounds;

        Vector3 scale = meshFilter.transform.lossyScale;
        Vector3 center = Vector3.Scale(meshBounds.center, scale);
        Vector3 size = Vector3.Scale(meshBounds.size, scale);

        Quaternion rotation = Quaternion.Euler(item.Data.preferredOrientation);

        Vector3 rotatedCenter = rotation * center;

        Vector3 right = rotation * Vector3.right;
        Vector3 up = rotation * Vector3.up;
        Vector3 forward = rotation * Vector3.forward;

        float halfHeight = (Mathf.Abs(right.y) * size.x + Mathf.Abs(up.y) * size.y + Mathf.Abs(forward.y) * size.z) * 0.5f;
        float halfDepth = (Mathf.Abs(right.z) * size.x + Mathf.Abs(up.z) * size.y + Mathf.Abs(forward.z) * size.z) * 0.5f;

        float bottomOffset = rotatedCenter.y - halfHeight;
        float backOffset = rotatedCenter.z - halfDepth;

        return (bottomOffset, backOffset);
    }

    public void PlaceItem(Item item = null)
    {
        if (isPlacingItem) return;

        if (item == null)
        {
            if (!IsItemValid())
            {
                Debug.Log("Item cannot be placed on the shelf.");
                currentItem = null;
                return;
            }

            currentItem = player.heldObject.GetComponent<Item>();
        }
        else
        {
            currentItem = item;
        }

        if (currentItem == null) return;

        if (heldItems.Contains(currentItem)) return; //make sure no duplicates

        isPlacingItem = true;

        currentItem.gameObject.layer = 2; //can't be interacted with while being placed

        Rigidbody rb = currentItem.GetComponent<Rigidbody>();
        if (rb != null)
            rb.isKinematic = true;

        currentItem.gameObject.SetActive(true);

        //Change container information if it is empty
        isFirstItemPlacement = heldItems.Count == 0;

        if (isFirstItemPlacement)
        {
            displayName = currentItem.Data.displayName;
            SetMaxItems();
            ComputeItemPlacements();
        }

        //take ownership from player
        if (item == null)
        {
            player.RemoveItemFromPlayer(currentItem.gameObject);
        }

        currentItem.transform.SetParent(transform);

        heldItems.Add(currentItem);

        currentItem.RollPlacementRotation();
        currentItem.isBeingPlaced = true;
    }

    void MoveToPlaceItem()
    {
        if (currentItem == null)
        {
            isPlacingItem = false;
            return;
        }

        int itemIndex = heldItems.Count - 1;
        if (itemIndex < 0 || itemIndex >= shelfPositions.Count)
        {
            isPlacingItem = false;
            return;
        }

        Rigidbody rb = currentItem.GetComponent<Rigidbody>();
        rb.isKinematic = true;

        currentItem.Held(true, transform);

        Vector3 targetPosition = shelfPositions[itemIndex];
        Quaternion targetRotation = currentItem.PlacementRotation;

        Vector3 newPosition = Vector3.Lerp(rb.position, transform.TransformPoint(targetPosition), moveSpeed * Time.fixedDeltaTime);
        Quaternion newRotation = Quaternion.Lerp(rb.rotation, transform.rotation * targetRotation, moveSpeed * Time.fixedDeltaTime);

        rb.Move(newPosition, newRotation);

        if (Vector3.Distance(rb.position, transform.TransformPoint(targetPosition)) < 0.01f && Quaternion.Angle(rb.rotation, transform.rotation * targetRotation) < 1f)
        {
            //finalize position
            rb.Move(transform.TransformPoint(targetPosition), transform.rotation * targetRotation);

            if (!background.gameObject.activeSelf)
                background.gameObject.SetActive(true);

            rb.isKinematic = true;

            if (isFirstItemPlacement)
            {
                if (scrambleCoroutine != null)
                    StopCoroutine(scrambleCoroutine);

                scrambleCoroutine = StartCoroutine(ScrambleDisplayName());

                isFirstItemPlacement = false;
            }
            else
            {
                UpdateUI();
            }

            bool shelfComplete = heldItems.Count == maxItems;
            if (shelfComplete)
            {
                OnShelfComplete();
            }
            else
            {
                background.material.color = incompleteColor;
                displayNameTxt.color = incompleteColor;
                currentItem.gameObject.layer = LayerMask.NameToLayer("Pickup");
            }
                        
            if (AudioManager.Instance != null)
                AudioManager.Instance.Play("Put Down");

            isPlacingItem = false;
            currentItem.isBeingPlaced = false;

            AddUpgradePoints(); //adds money if first time being placed on shelf

            if(currencyAndShelvedManager != null)
                currencyAndShelvedManager.UpdateShelvedCount(1);

            Debug.Log("Placed " + currentItem.name + " on the shelf.");
            currentItem = null;
        }
    }

    public void RemoveItem()
    {
        if (heldItems.Count == 0) return;

        Item item = heldItems[heldItems.Count - 1];
        heldItems.RemoveAt(heldItems.Count - 1);
        if (currencyAndShelvedManager != null)
            currencyAndShelvedManager.UpdateShelvedCount(-1);

        background.material.color = incompleteColor; 
        displayNameTxt.color = incompleteColor;

        if (heldItems.Count == 0)
        {
            maxItems = 0;
            displayName = "";
            shelfPositions.Clear();

            background.gameObject.SetActive(false);
        }

        UpdateUI();
    }

    public Item GetLastObject()
    {
        if (heldItems.Count > 0)
        {
            Item removedItem = heldItems[heldItems.Count - 1];
            return removedItem;
        }
        return null;
    }

    private void SetMaxItems()
    {
        if (spawner.items.Count == 0) return;

        foreach (ItemSpawnEntry entry in spawner.items)
        {
            Item itemInfo = entry.item.GetComponent<Item>();
            if (itemInfo == null) continue;

            if (itemInfo.Data.displayName == displayName)
            {
                maxItems = itemInfo.Data.rows * itemInfo.Data.columns;
                return;
            }
        }
    }

    private void OnShelfComplete()
    {
        SetItemsPickupEnabled(false);

        float hopDuration = PulseCompletedItems();

        if (hopDuration > 0f)
            DOVirtual.DelayedCall(hopDuration, CompleteShelfPresentation);
        else
            CompleteShelfPresentation();

        if (spawner.items.Count == 0) return;

        foreach (ItemSpawnEntry item in spawner.items)
        {
            Item itemInfo = item.item.GetComponent<Item>();
            if (itemInfo == null) continue;

            if (itemInfo.Data.displayName == displayName)
            {
                AddSkillPoints(item);
                return;
            }
        }
    }

    private void CompleteShelfPresentation()
    {
        if (completeParticles != null)
        {
            completeParticles.Clear();
            completeParticles.Play();
        }

        background.material.color = completeColor;
        displayNameTxt.color = completeColor;

        const float pulseDuration = 0.35f;
        PulseItemScales(pulseDuration);
        DOVirtual.DelayedCall(pulseDuration, () => SetItemsPickupEnabled(true));

        if (AudioManager.Instance != null)
            AudioManager.Instance.Play("Complete");
    }

    private List<Renderer> GetPercentageRenderers(Item item)
    {
        List<Renderer> percentageRenderers = new List<Renderer>();
        Renderer[] renderers = item.GetComponentsInChildren<Renderer>(true);

        foreach (Renderer renderer in renderers)
        {
            foreach (Material material in renderer.sharedMaterials)
            {
                if (material != null && material.HasProperty("_Percentage"))
                {
                    percentageRenderers.Add(renderer);
                    break;
                }
            }
        }

        return percentageRenderers;
    }

    private MaterialPropertyBlock GetPercentageBlock(Renderer renderer)
    {
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(block);
        block.SetFloat("_Percentage", 0f);
        renderer.SetPropertyBlock(block);
        return block;
    }

    private Tweener TweenPercentage(Renderer renderer, MaterialPropertyBlock block, float endValue, float duration, Ease ease)
    {
        return DOTween.To(
            () => block.GetFloat("_Percentage"),
            value =>
            {
                block.SetFloat("_Percentage", value);
                renderer.SetPropertyBlock(block);
            },
            endValue,
            duration).SetEase(ease);
    }

    private void ResetPercentage(Renderer renderer)
    {
        if (renderer == null)
            return;

        MaterialPropertyBlock block = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(block);
        block.SetFloat("_Percentage", 0f);
        renderer.SetPropertyBlock(block);
    }

    private void PulseItemScales(float duration)
    {
        foreach (Item item in heldItems)
        {
            if (item == null)
                continue;

            Transform itemTransform = item.transform;
            Vector3 originalScale = itemTransform.localScale;

            List<Renderer> itemRenderers = GetPercentageRenderers(item);
            List<MaterialPropertyBlock> itemBlocks = new List<MaterialPropertyBlock>();

            foreach (Renderer renderer in itemRenderers)
                itemBlocks.Add(GetPercentageBlock(renderer));

            Sequence pulse = DOTween.Sequence();
            pulse.Insert(0f, itemTransform.DOPunchScale(originalScale * 0.2f, duration, 1, 0f));

            for (int i = 0; i < itemRenderers.Count; i++)
            {
                pulse.Insert(0f, TweenPercentage(itemRenderers[i], itemBlocks[i], percentage, duration * 0.5f, Ease.OutQuad));
                pulse.Insert(duration * 0.5f, TweenPercentage(itemRenderers[i], itemBlocks[i], 0f, duration * 0.5f, Ease.InQuad));
            }

            pulse.SetLink(item.gameObject);
            pulse.OnKill(() =>
            {
                foreach (Renderer renderer in itemRenderers)
                    ResetPercentage(renderer);
            });
        }
    }

    private void SetItemsPickupEnabled(bool pickupEnabled)
    {
        int layer = pickupEnabled ? LayerMask.NameToLayer("Pickup") : 2;

        foreach (Item item in heldItems)
        {
            if (item == null)
                continue;

            item.gameObject.layer = layer;
            item.isFinishPulsing = !pickupEnabled;
        }
    }

    private float PulseCompletedItems()
    {
        const float hopHeight = 0.1f;
        const float hopUpTime = 0.12f;
        const float hopDownTime = 0.12f;
        const float hopStagger = 0.08f;

        float totalDuration = 0f;

        for (int i = 0; i < heldItems.Count; i++)
        {
            Item item = heldItems[i];
            if (item == null)
                continue;

            GameObject obj = item.gameObject;
            Transform itemTransform = obj.transform;
            itemTransform.DOKill();

            List<Renderer> itemRenderers = GetPercentageRenderers(item);
            List<MaterialPropertyBlock> itemBlocks = new List<MaterialPropertyBlock>();

            foreach (Renderer renderer in itemRenderers)
                itemBlocks.Add(GetPercentageBlock(renderer));

            Vector3 restPosition = itemTransform.localPosition;
            Vector3 hopPosition = restPosition + Vector3.up * hopHeight;
            float bouncePitch = 1f + (0.1f * i);

            Sequence hop = DOTween.Sequence();
            hop.AppendInterval(i * hopStagger);
            hop.Append(itemTransform.DOLocalMove(hopPosition, hopUpTime).SetEase(Ease.OutQuad));
            for (int r = 0; r < itemRenderers.Count; r++)
                hop.Join(TweenPercentage(itemRenderers[r], itemBlocks[r], percentage, hopUpTime, Ease.OutQuad));
            hop.Append(itemTransform.DOLocalMove(restPosition, hopDownTime).SetEase(Ease.InQuad));
            for (int r = 0; r < itemRenderers.Count; r++)
                hop.Join(TweenPercentage(itemRenderers[r], itemBlocks[r], 0f, hopDownTime, Ease.InQuad));
            hop.InsertCallback(i * hopStagger, () =>
            {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.Play("Bounce", bouncePitch);
            });
            hop.SetLink(obj);
            hop.OnKill(() =>
            {
                if (obj == null)
                    return;

                itemTransform.localPosition = restPosition;

                foreach (Renderer renderer in itemRenderers)
                    ResetPercentage(renderer);
            });

            totalDuration = Mathf.Max(totalDuration, (i * hopStagger) + hopUpTime + hopDownTime);
        }

        return totalDuration;
    }

    private void AddUpgradePoints()
    {
        if (currentItem.IsPlaced) return;
        
        currentItem.IsPlaced = true;
        if (currencyAndShelvedManager != null)
            currencyAndShelvedManager.ChangeUpgradePoints(1);

        if (SteamManager.instance != null)
        {
            SteamManager.instance.ItemShelvedCounter();
        }
    }

    private void AddSkillPoints(ItemSpawnEntry item)
    {
        if (item.isComplete) return;

        item.isComplete = true;
        if (currencyAndShelvedManager != null)
            currencyAndShelvedManager.ChangeSkillPoints(1);

        if (SteamManager.instance != null)
        {
            SteamManager.instance.CompletedShelvesCounter();
        }
    }

    private void UpdateUI()
    {
        displayNameTxt.text = heldItems.Count > 0 ? displayName : "";
    }

    public void CleanAndReorganize()
    {
        Debug.Log($"{name} has {transform.childCount} children before cleaning.");
        heldItems.Clear();
        shelfPositions.Clear();

        for (int i = 0; i < transform.childCount; i++)
        {
            Item item = transform.GetChild(i).GetComponent<Item>();

            if (item != null)
            {
                heldItems.Add(item);
            }
        }

        if (heldItems.Count == 0) return;

        currentItem = heldItems[0];
        displayName = currentItem.Data.displayName;

        SetMaxItems();
        ComputeItemPlacements();

        for (int i = 0; i<heldItems.Count; i++)
        {
            Item item = heldItems[i];
            item.Held(true, transform);

            Rigidbody rb = item.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.isKinematic = true;
            }

            item.transform.position = transform.TransformPoint(shelfPositions[i]);
            item.transform.rotation = transform.rotation * item.PlacementRotation;

            if (ui != null)
            {
                if (currencyAndShelvedManager != null)
                    currencyAndShelvedManager.UpdateShelvedCount(1);
            }
        }

        bool shelfComplete = heldItems.Count == maxItems;
        background.gameObject.SetActive(true);
        if (shelfComplete)
        {
            background.material.color = completeColor;
            displayNameTxt.color = completeColor;
        }
        else
        {
            background.material.color = incompleteColor;
            displayNameTxt.color = incompleteColor;
        }

        currentItem = null;
        UpdateUI();
    }

    //public void AssignToBuddy(bool assigned, RobotBuddyPile robot)
    //{
    //    if (assigned)
    //        robotList.Add(robot);
    //    else
    //        robotList.Remove(robot);

    //    isAssignedToBuddy = robotList.Count > 0;
    //}


    private IEnumerator ScrambleDisplayName()
    {
        float elapsed = 0f;

        while (elapsed < scrambleDuration)
        {
            char[] scrambled = new char[scrambleCharacterCount];

            for (int i = 0; i < scrambled.Length; i++)
            {
                scrambled[i] = scrambleCharacters[Random.Range(0, scrambleCharacters.Length)];
            }

            displayNameTxt.text = new string(scrambled);

            yield return new WaitForSeconds(scrambleInterval);
            elapsed += scrambleInterval;
        }

        // Show the full actual item name
        displayNameTxt.text = displayName;
        scrambleCoroutine = null;
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        foreach (Vector3 pos in shelfPositions)
        {
            Vector3 worldPosition = transform.TransformPoint(pos);
            Gizmos.DrawWireSphere(worldPosition, 0.15f);
        }
    }
}
