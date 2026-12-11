using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class RobotBuddySpawner : MonoBehaviour
{
    [SerializeField] private GameObject robotBuddyPrefab;
    [SerializeField] private List<Transform> patrolPoints;
    public bool isShelver;
    public float robotBuddySpeed;

    private void Start()
    {
        NavMeshAgent agent = robotBuddyPrefab.GetComponent<NavMeshAgent>();
        robotBuddySpeed = agent.speed; 
    }

    public void SpawnRobotBuddy()
    {
        GameObject buddy = Instantiate(robotBuddyPrefab, transform);
        buddy.transform.SetParent(null);

        NavMeshAgent agent = buddy.GetComponent<NavMeshAgent>();
        agent.speed = robotBuddySpeed;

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
