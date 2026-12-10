using UnityEngine;

public class Pile : MonoBehaviour
{
    [Header("Info")]
    [SerializeField] private ItemType itemType;
    [SerializeField] private Vector3 pileArea;


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blueViolet;

        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, pileArea);

        Gizmos.matrix = Matrix4x4.identity;
    }
}
