using UnityEngine;

public class DemoManager : MonoBehaviour
{
    public static DemoManager instance;

    [Header("Demo Status")]
    public bool isDemo;

    [Header("Skills")]
    public int maxLevel;

    [Header("Upgrades")]
    public int capacityMax;
    public int robotBuddyMax;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
}
