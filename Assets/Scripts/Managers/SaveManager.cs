using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance;

    [SerializeField] private float autoSaveTimeInterval;
    private float timeElapsed;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        //Save every certain time
        timeElapsed += Time.deltaTime;

        if (timeElapsed >= autoSaveTimeInterval)
        {
            SaveGame();
            timeElapsed = 0;
        }
    }

    public void SaveGame()
    {
        ES3Settings settings = new ES3Settings("SaveFile.es3");

        if (SteamManager.instance != null)
            SteamManager.instance.SaveSteamProgress();

        ES3AutoSaveMgr.Current.Save();

        Debug.Log("Auto Save completed.");
    }

    public void LoadGame(int index)
    {
        SceneManager.sceneLoaded += OnSaveSceneLoaded;
        SceneLoader.Instance.LoadSceneByIndex(index);
    }

    private void OnSaveSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSaveSceneLoaded;

        ES3AutoSaveMgr.Current.Load();

        ItemChecker[] checkers = FindObjectsByType<ItemChecker>();
        foreach (ItemChecker checker in checkers)
        {
            checker.CleanAndReorganize();
        }

        RobotBuddyPile[] pilers = FindObjectsByType<RobotBuddyPile>();
        foreach (RobotBuddyPile piler in pilers)
        {
            if (piler.enabled)
                piler.CleanAndReorganize();
        }

        RobotBuddy[] shelvers = FindObjectsByType<RobotBuddy>();
        foreach (RobotBuddy shelver in shelvers)
        {
            if (shelver.enabled)
                shelver.CleanAndReorganize();
        }

        PlayerInteraction playerInteraction = Object.FindAnyObjectByType<PlayerInteraction>();
        playerInteraction.CleanAndReorganize();

        PlayerSkills playerSkills = Object.FindAnyObjectByType<PlayerSkills>();
        playerSkills.OnLoading();

        PlayerUpgrade playerUpgrades = Object.FindAnyObjectByType<PlayerUpgrade>();
        playerUpgrades.OnLoading();
    }
}