using System.Collections.Generic;
using UnityEngine;

public class RobotBuddySpawner : MonoBehaviour
{
    [SerializeField] private GameObject robotBuddyPrefab;
    [SerializeField] private List<Transform> patrolPoints;
    public bool isShelver;

    public void SpawnRobotBuddy()
    {
        GameObject buddy = Instantiate(robotBuddyPrefab, transform);
        buddy.transform.SetParent(null);
        
        RobotBuddyPile piler = buddy.GetComponent<RobotBuddyPile>();
        piler.patrolPoints = patrolPoints;
        
        RobotBuddy shelver = buddy.GetComponent<RobotBuddy>();
        shelver.patrolPoints = patrolPoints;

        if (isShelver)
        {
            piler.enabled = false;
            shelver.enabled = true;
        }
    }
}
