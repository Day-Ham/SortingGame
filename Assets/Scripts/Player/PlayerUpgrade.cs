using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerUpgrade : MonoBehaviour
{
    [Header("Capacity")]
    [SerializeField] private int capacityInitialPrice;
    [SerializeField] private int capacityCurrentPrice;
    [SerializeField] private int upgradeCapacity = 0;
    [SerializeField] private int maxCapacity = 10;
    [SerializeField] private TMP_Text capacityPriceTxt;
    [SerializeField] private Slider upgradeCapacitySlider;
    [SerializeField] private Button capacityBuyBtn;

    [Header("Sprint")]
    [SerializeField] private int sprintInitialPrice;
    [SerializeField] private int sprintCurrentPrice;
    [SerializeField] private bool canSprint = false;
    public bool CanSprint => canSprint;
    [SerializeField] private TMP_Text sprintPriceTxt;
    [SerializeField] private Slider upgradeSprintSlider;
    [SerializeField] private Button sprintBuyBtn;

    [Header("Reach")]
    [SerializeField] private int reachInitialPrice;
    [SerializeField] private int reachCurrentPrice;
    [SerializeField] private int upgradeReach = 0;
    [SerializeField] private int maxReach = 10;
    [SerializeField] private TMP_Text reachPriceTxt;
    [SerializeField] private Slider upgradeReachSlider;
    [SerializeField] private Button reachBuyBtn;

    [Header("Jump")]
    [SerializeField] private int jumpInitialPrice;
    [SerializeField] private int jumpCurrentPrice;
    [SerializeField] private int upgradeJump = 0;
    [SerializeField] private int maxJump = 3;
    [SerializeField] private TMP_Text jumpPriceTxt;
    [SerializeField] private Slider upgradeJumpSlider;
    [SerializeField] private Button jumpBuyBtn;

    [Header("RobotBuddy")]
    [SerializeField] private int robotBuddyInitialPrice;
    [SerializeField] private int robotBuddyCurrentPrice;
    [SerializeField] private int boughtRobotBuddy = 0;
    public int BoughtRobotBuddy => boughtRobotBuddy;
    [SerializeField] private int maxRobotBuddy = 8;
    [SerializeField] private TMP_Text robotBuddyPriceTxt;
    [SerializeField] private Slider upgradeRobotBuddySlider;
    [SerializeField] private Button robotBuddyBuyBtn;
    [SerializeField] private TMP_Text robotBuddyDescription;

    [Header("Software Update")]
    [SerializeField] private GameObject softwareUpgradeObj;
    [SerializeField] private int softwareInitialPrice;
    [SerializeField] private int softwareCurrentPrice;
    [SerializeField] private bool isSoftwareUpdated = false;
    public bool IsSoftwareUpdated => isSoftwareUpdated;
    [SerializeField] private TMP_Text softwarePriceTxt;
    [SerializeField] private Slider upgradeSoftwareSlider;
    [SerializeField] private Button softwareBuyBtn;

    [Header("Points")]
    [SerializeField] private int totalPointsSpent;

    [Header("Reset")]
    [SerializeField] private Button resetButton;
    public GameObject resetPrompt;
    [SerializeField] private Button confirmResetButton;
    [SerializeField] private Button cancelResetButton;

    [Header("Other UI Elements")]
    public GameObject upgradesMenu;
    [SerializeField] private Button closeButton;
    public bool isSecondarySelected;
    [SerializeField] private GameObject quickPrompt;
    private TMP_Text promptText;
    [SerializeField] private GameObject demoPrompt;
    private TMP_Text demoPromptText;


    //Upgrade References
    private PlayerMovement playerMovement;
    private PlayerInteraction playerInteraction;
    private PlayerTutorial playerTutorial;
    private RobotBuddySpawner robotBuddySpawner;
    private CurrencyAndShelvedCountManager currencyAndShelvedManager;
    private RobotBuddyBehaviorSwitcher robotBuddyswitcher;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        playerInteraction = GetComponent<PlayerInteraction>();
        playerTutorial = GetComponent<PlayerTutorial>();
        robotBuddySpawner = FindAnyObjectByType<RobotBuddySpawner>();
        currencyAndShelvedManager = FindAnyObjectByType<CurrencyAndShelvedCountManager>();
        robotBuddyswitcher = FindAnyObjectByType<RobotBuddyBehaviorSwitcher>();
    }

    private void Start()
    {
        resetButton.onClick.AddListener(OpenResetPrompt);
        confirmResetButton.onClick.AddListener(ResetUpgrades);
        cancelResetButton.onClick.AddListener(CloseResetPrompt);
        closeButton.onClick.AddListener(CloseUpgradesMenu);

        capacityBuyBtn.onClick.AddListener(BuyUpgradeCapacity);
        sprintBuyBtn.onClick.AddListener(BuyUpgradeSprint);
        reachBuyBtn.onClick.AddListener(BuyUpgradeReach);
        jumpBuyBtn.onClick.AddListener(BuyUpgradeJump);
        robotBuddyBuyBtn.onClick.AddListener(BuyARobotBuddy);
        softwareBuyBtn.onClick.AddListener(BuySoftwareUpdate);

        promptText = quickPrompt.GetComponent<TMP_Text>(); 
        demoPromptText = demoPrompt.GetComponent<TMP_Text>(); 

        OnLoading();
        UpdateAllUIPrices();

        isSecondarySelected = false;
    }

    private void Update()
    {
        if (UserInput.instance == null && PauseManager.instance == null) return;

        if (UserInput.instance.ResetBindingsInput)
        {
            if (upgradesMenu.activeInHierarchy && !resetPrompt.activeInHierarchy)
                OpenResetPrompt();
        }

        if (UserInput.instance.EscapeInput)
        {
            if (isSecondarySelected)
            {
                SetsUIElementToSelectOnInteraction setUI = upgradesMenu.GetComponent<SetsUIElementToSelectOnInteraction>();
                if (setUI == null) return;
                setUI.ReturnToParent();
                return;
            }

            if (resetPrompt.activeInHierarchy)
            {
                CloseResetPrompt();
                return;
            }
            else if (upgradesMenu.activeInHierarchy)
            {
                CloseUpgradesMenu();
            }
        }

        if (UserInput.instance.UpgradeInput && !PauseManager.instance.isPaused && !isSecondarySelected)
        {
            if (!upgradesMenu.activeInHierarchy)
            {
                OpenUpgradesMenu();
            }
            else if (upgradesMenu.activeInHierarchy && !resetPrompt.activeInHierarchy)
            {
                CloseUpgradesMenu();
            }
        }
    }

    #region GeneralUse
    private bool TryBuyUpgrade(ref int price)
    {
        if (currencyAndShelvedManager.upgradePoints < price)
            return false;

        currencyAndShelvedManager.ChangeUpgradePoints(-price);

        totalPointsSpent += price;

        price += Mathf.CeilToInt(price * 0.5f);

        return true;
    }

    public void UpdateCooldownSlider(Slider slider, float cooldownTime, float cooldownTimer)
    {
        slider.value = 1f - (cooldownTimer / cooldownTime);
    }

    public void FillBuySlider(Slider slider, int slideValue, int maxValue)
    {
        slider.value = (float)slideValue / maxValue;
    }
    #endregion

    #region Buy Upgrade
    public void BuyUpgradeCapacity()
    {
        if (upgradeCapacity >= maxCapacity) return;

        if (DemoManager.instance != null && DemoManager.instance.isDemo)
        {
            if (upgradeCapacity >= DemoManager.instance.capacityMax)
            {
                if (demoPromptText != null)
                    demoPromptText.text = "Get the full game to experience more!";

                demoPrompt.SetActive(true);
                return;
            }
        }

        if (!TryBuyUpgrade(ref capacityCurrentPrice))
            return;

        if (DemoManager.instance != null && DemoManager.instance.isDemo && upgradeCapacity == 4)
        {
            upgradeCapacity += 1;
            playerInteraction.UpgradeCapacity(1);
        }
        else
        {
            upgradeCapacity += 2;
            playerInteraction.UpgradeCapacity(2);
        }

        UpdateAllUIPrices();

        FillBuySlider(upgradeCapacitySlider, upgradeCapacity, maxCapacity);

        if(SteamManager.instance != null)
            SteamManager.instance.UpgradePurchased(0, upgradeCapacity, maxCapacity);

        if (SaveManager.instance != null)
            SaveManager.instance.SaveGame();
    }

    public void BuyUpgradeSprint()
    {
        if (canSprint)
            return;

        if (!TryBuyUpgrade(ref sprintCurrentPrice))
            return;

        canSprint = true;
        playerMovement.UnlockSprint();

        playerTutorial.UpdateTutorialText(11);

        UpdateAllUIPrices();

        FillBuySlider(upgradeSprintSlider, 1, 1);

        if (SteamManager.instance != null)
            SteamManager.instance.UpgradePurchased(1, 1, 1);
        
        if (SaveManager.instance != null)
            SaveManager.instance.SaveGame();
    }

    public void BuyUpgradeReach()
    {
        if (upgradeReach >= maxReach)
            return;

        if (!TryBuyUpgrade(ref reachCurrentPrice))
            return;

        upgradeReach += 2;

        playerInteraction.UpgradeReach(2);

        UpdateAllUIPrices();

        FillBuySlider(upgradeReachSlider, upgradeReach, maxReach);

        if (SteamManager.instance != null)
            SteamManager.instance.UpgradePurchased(2, upgradeReach, maxReach);

        if (SaveManager.instance != null)
            SaveManager.instance.SaveGame();
    }

    public void BuyUpgradeJump()
    {
        if (upgradeJump >= maxJump)
            return;

        if (!TryBuyUpgrade(ref jumpCurrentPrice))
            return;

        upgradeJump++;

        playerMovement.UpgradeJump();

        UpdateAllUIPrices();

        FillBuySlider(upgradeJumpSlider, upgradeJump, maxJump);

        if (SteamManager.instance != null)
            SteamManager.instance.UpgradePurchased(3, upgradeJump, maxJump);

        if (SaveManager.instance != null)
            SaveManager.instance.SaveGame();
    }

    public void BuyARobotBuddy()
    {
        if (boughtRobotBuddy >= maxRobotBuddy) return;

        if (DemoManager.instance != null && DemoManager.instance.isDemo)
        {
            if (boughtRobotBuddy >= DemoManager.instance.robotBuddyMax)
            {
                if (demoPromptText != null)
                    demoPromptText.text = "Get the full game to experience more!";

                demoPrompt.SetActive(true);
                return;
            }
        }

        if (!TryBuyUpgrade(ref robotBuddyCurrentPrice)) return;

        boughtRobotBuddy++;
       
        if (SteamManager.instance != null)
            SteamManager.instance.UnlockAchievement(eAchievement.LittleBuddy);

        robotBuddySpawner.SpawnRobotBuddy();

        UpdateAllUIPrices();

        FillBuySlider(upgradeRobotBuddySlider, boughtRobotBuddy, maxRobotBuddy);

        softwareUpgradeObj.SetActive(true);

        if (SteamManager.instance != null)
            SteamManager.instance.UpgradePurchased(4, boughtRobotBuddy, maxRobotBuddy);

        if (SaveManager.instance != null)
            SaveManager.instance.SaveGame();
    }

    public void BuySoftwareUpdate()
    {
        if (isSoftwareUpdated)
            return;

        if (!TryBuyUpgrade(ref softwareCurrentPrice))
            return;

        isSoftwareUpdated = true;
        robotBuddyswitcher.SwitchToShelver();

        UpdateAllUIPrices();

        FillBuySlider(upgradeSoftwareSlider, 1, 1);

        robotBuddyDescription.text = "Summons a little companion that places items on the shelves";

        if (SteamManager.instance != null)
            SteamManager.instance.UpgradePurchased(5, 1, 1);

        if (SaveManager.instance != null)
            SaveManager.instance.SaveGame();
    }

    private void UpdateUIPrices(int currentPrice, TMP_Text text, Button btn, bool maxedUpgrade)
    {
        if (maxedUpgrade)
        {
            text.text = "MAX";
            text.color = Color.white;
            btn.interactable = false;
            return;
        }

        text.text = currentPrice.ToString("F0");
        
        if (currencyAndShelvedManager.upgradePoints < currentPrice)
        {
            text.color = Color.darkRed;
            btn.interactable = false;
        }
        else
        {
            text.color = Color.white;
            btn.interactable = true;
        }
    }

    private void UpdateAllUIPrices()
    {
        UpdateUIPrices(capacityCurrentPrice, capacityPriceTxt, capacityBuyBtn, (upgradeCapacity >= maxCapacity));
        UpdateUIPrices(sprintCurrentPrice, sprintPriceTxt, sprintBuyBtn, canSprint);
        UpdateUIPrices(reachCurrentPrice, reachPriceTxt, reachBuyBtn, (upgradeReach >= maxReach));
        UpdateUIPrices(jumpCurrentPrice, jumpPriceTxt, jumpBuyBtn, (upgradeJump >= maxJump));
        UpdateUIPrices(robotBuddyCurrentPrice, robotBuddyPriceTxt, robotBuddyBuyBtn, (boughtRobotBuddy >= maxRobotBuddy));
        UpdateUIPrices(softwareCurrentPrice, softwarePriceTxt, softwareBuyBtn, isSoftwareUpdated);
    }

    #endregion

    public void OnLoading()
    {
        FillBuySlider(upgradeCapacitySlider, upgradeCapacity, maxCapacity);

        if (canSprint)
        {
            playerMovement.UnlockSprint();
            FillBuySlider(upgradeSprintSlider, 1, 1);                
        }

        FillBuySlider(upgradeReachSlider, upgradeReach, maxReach);
        FillBuySlider(upgradeJumpSlider, upgradeJump, maxJump);
        FillBuySlider(upgradeRobotBuddySlider, boughtRobotBuddy, maxRobotBuddy);

        if (boughtRobotBuddy > 0)
        {
            softwareUpgradeObj.SetActive(true);
        }

        if (isSoftwareUpdated)
        {
            FillBuySlider(upgradeSoftwareSlider, 1, 1);
            robotBuddyDescription.text = "Summons a little companion that places items on the shelves";
        }

        UpdateAllUIPrices();

        if (SteamManager.instance != null)
        {
            SteamManager.instance.UpgradePurchased(0, upgradeCapacity, maxCapacity);
            
            if (canSprint)
            {
                SteamManager.instance.UpgradePurchased(1, 1, 1);
            }

            SteamManager.instance.UpgradePurchased(2, upgradeReach, maxReach);
            SteamManager.instance.UpgradePurchased(3, upgradeJump, maxJump);
            SteamManager.instance.UpgradePurchased(4, boughtRobotBuddy, maxRobotBuddy);

            if (isSoftwareUpdated)
            {
                SteamManager.instance.UpgradePurchased(5, 1, 1);
            }

            Debug.Log("Upgrades succeeded in loading save file for Steam Manager");
            return;
        }
        Debug.Log("Upgrades failed to load save file for Steam Manager");
    }

    #region Menu and Prompt Handling
    private void OpenUpgradesMenu()
    {
        if (GameUIManager.instance != null)
        {
            GameUIManager.instance.SetAsCurrentOpenMenu(upgradesMenu);
            UpdateAllUIPrices();
        }
    }

    private void CloseUpgradesMenu()
    {
        if (GameUIManager.instance != null)
        {
            GameUIManager.instance.CloseMenu(upgradesMenu);
        }
    }

    private void OpenResetPrompt()
    {
        if (GameUIManager.instance != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            GameUIManager.instance.TweenOpen(resetPrompt);
        }
    }

    private void CloseResetPrompt()
    {
        if(GameUIManager.instance != null)
        {
            GameUIManager.instance.TweenClose(resetPrompt);
        }
    }
    #endregion

    public void ResetUpgrades()
    {
        //Capacity & Reach
        upgradeCapacity = 0;
        upgradeCapacitySlider.value = 0f;
        capacityCurrentPrice = capacityInitialPrice;

        upgradeReach = 0;
        upgradeReachSlider.value = 0f;
        reachCurrentPrice = reachInitialPrice;

        playerInteraction.ResetCapacityAndReach();


        //Sprint & Jump
        canSprint = false;
        upgradeSprintSlider.value = 0f;
        sprintCurrentPrice = sprintInitialPrice;

        upgradeJump = 0;
        upgradeJumpSlider.value = 0f;
        reachCurrentPrice = reachInitialPrice;

        playerMovement.ResetSprintAndJump();


        //RobotBuddy
        //ResetRobotBuddy();
        boughtRobotBuddy = 0;
        upgradeRobotBuddySlider.value = 0f;
        robotBuddyCurrentPrice = robotBuddyInitialPrice;
        robotBuddyDescription.text = "Summons a little companion that places items near the correct shelves";

        softwareUpgradeObj.SetActive(false);
        isSoftwareUpdated = false;
        upgradeSoftwareSlider.value = 0f;
        softwareCurrentPrice = softwareInitialPrice;
        
        robotBuddyswitcher.ResetRobotBuddies();
        
        //Currency
        currencyAndShelvedManager.ChangeUpgradePoints(totalPointsSpent);
        totalPointsSpent = 0;

        UpdateAllUIPrices();
        CloseResetPrompt();
    }

    public void ResetRobotBuddy()
    {
        //Robots
        RobotBuddyPile[] robots = Object.FindObjectsByType<RobotBuddyPile>();

        if (robots.Length == 0) return;

        foreach (RobotBuddyPile robot in robots)
        {
            Item item = robot.targetItem;
            if (item != null)
            {
                robot.isResetting = true;
            }
        }

        //// Shelves
        //ItemChecker[] shelves = Object.FindObjectsByType<ItemChecker>();

        //if (shelves.Length == 0) return;
        
        //foreach (ItemChecker shelf in shelves)
        //{
        //    if (!shelf.isAssignedToBuddy && shelf.robotList.Count == 0) continue;

        //    shelf.isAssignedToBuddy = false;
        //    shelf.robotList.Clear();

        //    shelf.moveSpeed = shelf.initialMoveSpeed;
        //}

        boughtRobotBuddy = 0;
        upgradeRobotBuddySlider.value = 0f;
        robotBuddyCurrentPrice = robotBuddyInitialPrice;
    }

    // QA EDITOR
    public void BuyMaxUpgradess()
    {
        //Capacity
        for (int i = 0; i < maxCapacity; i++)
        {
            if (upgradeCapacity >= maxCapacity)
                break;

            upgradeCapacity += 2;

            playerInteraction.UpgradeCapacity(2);

            FillBuySlider(upgradeCapacitySlider, upgradeCapacity, maxCapacity);
        }

        //Sprint
        if (!canSprint)
        {
            canSprint = true;
            playerMovement.UnlockSprint();
            FillBuySlider(upgradeSprintSlider, 1, 1);
        }

        //Reach
        for (int i = 0; i < maxReach; i++)
        {
            if (upgradeReach >= maxReach)
                break;

            upgradeReach += 2;

            playerInteraction.UpgradeReach(2);

            FillBuySlider(upgradeReachSlider, upgradeReach, maxReach);
        }

        //Jump
        for (int i = 0; i < maxJump; i++)
        {
            if (upgradeJump >= maxJump) break;

            upgradeJump++;

            playerMovement.UpgradeJump();

            FillBuySlider(upgradeJumpSlider, upgradeJump, maxJump);
        }

        if (SteamManager.instance != null)
        {
            SteamManager.instance.UpgradePurchased(0, upgradeCapacity, maxCapacity);

            if (canSprint)
            {
                SteamManager.instance.UpgradePurchased(1, 1, 1);
            }

            SteamManager.instance.UpgradePurchased(2, upgradeReach, maxReach);
            SteamManager.instance.UpgradePurchased(3, upgradeJump, maxJump);
        }
    }

    public void BuyAllRobotBuddies()
    {
        for (int i = 0; i < maxRobotBuddy; i++)
        {
            if (boughtRobotBuddy >= maxRobotBuddy) return;

            boughtRobotBuddy++;

            robotBuddySpawner.SpawnRobotBuddy();

            FillBuySlider(upgradeRobotBuddySlider, boughtRobotBuddy, maxRobotBuddy);
        }

        //Software update
        if (!isSoftwareUpdated)
        {
            isSoftwareUpdated = true;
            softwareUpgradeObj.SetActive(true);
            robotBuddyswitcher.SwitchToShelver();
            FillBuySlider(upgradeSoftwareSlider, 1, 1);
            robotBuddyDescription.text = "Summons a little companion that places items on the shelves";
        }

        if (SteamManager.instance != null)
        {
            SteamManager.instance.UpgradePurchased(4, boughtRobotBuddy, maxRobotBuddy);

            if (isSoftwareUpdated)
            {
                SteamManager.instance.UpgradePurchased(5, 1, 1);
            }
        }
            
    }  
}
