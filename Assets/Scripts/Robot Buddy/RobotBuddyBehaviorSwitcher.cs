using System.Collections.Generic;
using UnityEngine;

public class RobotBuddyBehaviorSwitcher : MonoBehaviour
{
    private Dictionary<int, (RobotBuddyPile piler, RobotBuddy shelver)> robotBuddyDictionary = new();

    private RobotBuddySpawner robotBuddySpawner;

    private void Awake()
    {
        robotBuddySpawner = FindAnyObjectByType<RobotBuddySpawner>();
    }
    private void GetAllRobotBuddies()
    {
        RobotBuddyPile[] pilers = FindObjectsByType<RobotBuddyPile>();

        if (pilers.Length == 0) return;
        
        for (int i = 0; i < pilers.Length; i++)
        {
            RobotBuddyPile piler = pilers[i];
            RobotBuddy shelver = piler.GetComponent<RobotBuddy>();
            if (shelver != null)
            {
                robotBuddyDictionary.Add(i, (piler, shelver));
            }
        }
    }

    public void SwitchToShelver()
    {
        robotBuddyDictionary.Clear();
        
        GetAllRobotBuddies();

        if (robotBuddyDictionary.Count == 0) return;

        for (int i = 0; i < robotBuddyDictionary.Count; i++)
        {
            RobotBuddyPile piler = robotBuddyDictionary[i].piler;
            RobotBuddy shelver = robotBuddyDictionary[i].shelver;

            if (piler.targetItem != null)
            {
                shelver.targetItem = piler.targetItem;

                if (piler.holdPoint.childCount > 0)
                {
                    shelver.heldObject = piler.targetItem.gameObject;
                }
            }

            shelver.targetDestination = piler.targetDestination;

            bool beamActive = false;
            if (piler.tractorBeamObject.activeInHierarchy)
            {
                beamActive = true;
            }

            piler.enabled = false;
            shelver.enabled = true;
            shelver.SetTractorBeamActive(beamActive);
        }

        robotBuddySpawner.isShelver = true;
    }

    public void ResetRobotBuddies()
    {
        robotBuddyDictionary.Clear();

        GetAllRobotBuddies();

        if (robotBuddyDictionary.Count == 0) return;

        for (int i = 0; i < robotBuddyDictionary.Count; i++)
        {
            RobotBuddyPile piler = robotBuddyDictionary[i].piler;
            RobotBuddy shelver = robotBuddyDictionary[i].shelver;

            if (piler.enabled)
                piler.isResetting = true;
            
            if (shelver.enabled)
                shelver.isResetting = true;
        }

        robotBuddySpawner.isShelver = false;
        robotBuddySpawner.robotBuddySpeed = 2f;
    }
}
