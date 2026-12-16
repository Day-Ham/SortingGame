using UnityEngine;

public class Item : MonoBehaviour
{
    [Header("Item Data")]
    [SerializeField] private ItemData itemData;
    public ItemData Data => itemData;
    public bool IsHeld /*{ get; private set; }*/;
    public Transform HeldBy /*{ get; private set; }*/;

    [Header("Support Detection")]
    [SerializeField] private LayerMask supportLayers;
    [SerializeField] private LayerMask itemLayers;
    [SerializeField] private float supportCheckDistance = 0.1f;
    private static readonly Collider[] overlapBuffer = new Collider[32];

    [Header("Settle Settings")]
    [SerializeField] private float stopSpeed = 0.05f;
    [SerializeField] private float stopTime = 0.2f;
    private float stoppedTimer;
    public Vector3 placementRotationOffset;

    [Header("Item Components")]
    [SerializeField] private MeshFilter[] mf;
    private Rigidbody rb;

    [Header("Status")]
    public bool isBeingPlaced;
    public bool isFinishPulsing;
    public bool IsPlaced;
    public bool isInShelf;
    public bool inZeroGravity;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        mf = GetComponentsInChildren<MeshFilter>();
    }

    private void FixedUpdate()
    {
        if (isBeingPlaced || isFinishPulsing || IsHeld || isInShelf || rb.isKinematic)
        {
            stoppedTimer = 0f;
            return;
        }

        if (inZeroGravity) return;

        if (rb.linearVelocity.sqrMagnitude <= stopSpeed && rb.angularVelocity.sqrMagnitude < stopSpeed)
        {
            stoppedTimer += Time.fixedDeltaTime;
            if (stoppedTimer >= stopTime)
            {
                rb.isKinematic = true;
            }
        }
        else
        {
            stoppedTimer = 0;
        }
    }

    public void WakeSurroundingItems()
    {
        if (mf == null || mf.Length == 0) return;

        foreach (MeshFilter meshfilter in mf)
        {
            Bounds localBounds = meshfilter.sharedMesh.bounds;

            Vector3 worldCenter = transform.TransformPoint(localBounds.center) + (Vector3.up * supportCheckDistance);

            Vector3 scaledExtents = Vector3.Scale(localBounds.extents, transform.lossyScale);
            Vector3 paddedExtents = scaledExtents + (Vector3.one * supportCheckDistance);

            int surroundingItems = Physics.OverlapBoxNonAlloc(worldCenter, paddedExtents, overlapBuffer, transform.rotation, itemLayers);

            for (int i = 0; i < surroundingItems; i++)
            {
                Collider hit = overlapBuffer[i];

                if (hit.attachedRigidbody == rb) continue;

                Item neighbor = hit.GetComponentInParent<Item>();

                if (neighbor == null || neighbor == this) continue;
                
                neighbor.SetNonKinematicAndCheckSurroundingItems();
            }
        }
    }

    public void SetNonKinematicAndCheckSurroundingItems()
    {
        if (IsHeld || !rb.isKinematic || isInShelf) return;

        stoppedTimer = 0f;
        rb.isKinematic = false;
        rb.WakeUp();

        WakeSurroundingItems();
    }

    public void RollPlacementRotation()
    {
        if (itemData == null || !itemData.useRandomRotation)
        {
            placementRotationOffset = Vector3.zero;
            return;
        }

        Vector3 range = itemData.randomRotationOffset;
        placementRotationOffset = new Vector3(
            Random.Range(-Mathf.Abs(range.x), Mathf.Abs(range.x)),
            Random.Range(-Mathf.Abs(range.y), Mathf.Abs(range.y)),
            Random.Range(-Mathf.Abs(range.z), Mathf.Abs(range.z)));
    }

    public Quaternion PlacementRotation
    {
        get
        {
            Vector3 euler = itemData.preferredOrientation;
            if (itemData.useRandomRotation)
                euler += placementRotationOffset;

            return Quaternion.Euler(euler);
        }
    }

    public void Held(bool held, Transform holder = null)
    {
        IsHeld = held;
        if (held)
        {
            HeldBy = holder;
            stoppedTimer = 0f;
            rb.isKinematic = true;
        }
        else
        {
            HeldBy = null;
        }

        if (held)
        {
            stoppedTimer = 0f;
            rb.isKinematic = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Shelf") && gameObject.GetComponentInParent<ItemChecker>())
        {
            isInShelf = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Shelf"))
        {
            isInShelf = false;
        }
    }

    private void OnDrawGizmos()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();

        if (meshFilter == null || meshFilter.sharedMesh == null) return;

        Bounds localBounds = meshFilter.sharedMesh.bounds;
        Vector3 worldCenter = transform.TransformPoint(localBounds.center) + (Vector3.up * supportCheckDistance);
        Vector3 scaledExtents = Vector3.Scale(localBounds.extents, transform.lossyScale);
        Vector3 paddedExtents = (scaledExtents + (Vector3.one * supportCheckDistance)) * 2f;


        Gizmos.color = Color.green;
        Matrix4x4 oldMatrix = Gizmos.matrix;
        Gizmos.matrix = Matrix4x4.TRS(worldCenter, transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, paddedExtents);
        Gizmos.matrix = oldMatrix;
    }
}