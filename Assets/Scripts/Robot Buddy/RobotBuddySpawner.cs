using System.Collections.Generic;
using UnityEngine;

public class RobotBuddySpawner : MonoBehaviour
{
    [SerializeField] private GameObject robotBuddyPrefab;
    [SerializeField] private List<Transform> patrolPoints;

    public void SpawnRobotBuddy()
    {
        GameObject buddy = Instantiate(robotBuddyPrefab, transform);
        buddy.transform.SetParent(null);
        buddy.GetComponent<RobotBuddyPile>().patrolPoints = patrolPoints;
    }
}
