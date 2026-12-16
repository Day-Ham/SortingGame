using DG.Tweening;
using NUnit.Framework;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class QAEditor : MonoBehaviour
{
    [SerializeField] private GameObject editorPanel;
    private bool openPanel;

    [Header("Currency")]
    [SerializeField] private TMP_InputField skillPointsInputField;
    [SerializeField] private int skillPoints;
    [SerializeField] private TMP_InputField upgradePointsInputField;
    [SerializeField] private int upgradePoints;
    [SerializeField] private Button applyPointsButton;
    [SerializeField] private Button resetPointsButton;

    [Header("Skills")]
    [SerializeField] private Button maxLevelSkills;
    [SerializeField] private Button resetLevelSkills;

    [Header("Upgrades")]
    [SerializeField] private Button maxLevelUpgrades;
    [SerializeField] private Button resetLevelUpgrades;
    [SerializeField] private Toggle includeRobotBuddy;

    [Header("Scene")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button loadSaveGameButton;

    [Header("Auto Sort")]
    [SerializeField] private Button autoSortButton;

    private PlayerSkills skills;
    private PlayerUpgrade upgrades;
    private CurrencyAndShelvedCountManager currencyAndShelvedManager;
    private PlayerInput playerInput;
    private PlayerInteraction playerInteraction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        skills = FindAnyObjectByType<PlayerSkills>(); 
        upgrades = FindAnyObjectByType<PlayerUpgrade>();
        playerInput = FindAnyObjectByType<PlayerInput>();
        currencyAndShelvedManager = FindAnyObjectByType<CurrencyAndShelvedCountManager>();
        playerInteraction = FindAnyObjectByType<PlayerInteraction>();

        openPanel = false;
        editorPanel.SetActive(false);

        applyPointsButton.onClick.AddListener(ApplyPoints);
        resetPointsButton.onClick.AddListener(ResetPoints);

        maxLevelSkills.onClick.AddListener(MaxLevelSkills);
        resetLevelSkills.onClick.AddListener(ResetLevelSkills);

        maxLevelUpgrades.onClick.AddListener(MaxLevelUpgrades);
        resetLevelUpgrades.onClick.AddListener(ResetLevelUpgrades);

        newGameButton.onClick.AddListener(NewGame);
        loadSaveGameButton.onClick.AddListener(LoadStage);

        autoSortButton.onClick.AddListener(SortAll);
    }

    // Update is called once per frame
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
        {
            openPanel = !openPanel;
            OpenEditorPanel(openPanel);
        }   
    }

    private void OpenEditorPanel(bool open)
    {
        editorPanel.SetActive(open);

        if (open)
        {
            playerInput.SwitchCurrentActionMap("UI");

            PauseManager.instance.PauseGame();
        }
        else
        {
            playerInput.SwitchCurrentActionMap("Player");

            PauseManager.instance.ResumeGame();
        }
    }

    private void ApplyPoints()
    {
        if (int.TryParse(skillPointsInputField.text, out int skillValue) && int.TryParse(upgradePointsInputField.text, out int upgradeValue))
        {
            skillPoints = skillValue;
            upgradePoints = upgradeValue;
        }
        else
        {
            if (!int.TryParse(skillPointsInputField.text, out _))
            {
                skillPointsInputField.placeholder.GetComponent<TMP_Text>().text = "Enter integer...";
            }

            if (!int.TryParse(upgradePointsInputField.text, out _))
            {
                upgradePointsInputField.placeholder.GetComponent<TMP_Text>().text = "Enter integer...";
            }
        }

        currencyAndShelvedManager.skillPoints = skillPoints;
        currencyAndShelvedManager.upgradePoints = upgradePoints;

        currencyAndShelvedManager.UpdateUI(); // return to private on final build
    }

    private void ResetPoints()
    {
        currencyAndShelvedManager.skillPoints = 0;
        currencyAndShelvedManager.upgradePoints = 0;

        skillPointsInputField.text = "";
        upgradePointsInputField.text = "";

        skillPointsInputField.placeholder.GetComponent<TMP_Text>().text = "Enter integer...";
        upgradePointsInputField.placeholder.GetComponent<TMP_Text>().text = "Enter integer...";

        currencyAndShelvedManager.UpdateUI(); // return to private on final build
    }

    private void MaxLevelSkills()
    {
        skills.BuyMaxSkills();
    }

    private void ResetLevelSkills()
    {
        skills.ResetSkills();
    }

    private void MaxLevelUpgrades()
    {
        upgrades.BuyMaxUpgradess();

        if (includeRobotBuddy.isOn)
        {
            upgrades.BuyAllRobotBuddies();
        }
    }

    private void ResetLevelUpgrades()
    {
        upgrades.ResetUpgrades();
    }

    private void NewGame()
    {
        PauseManager.instance.ResumeGame();
        SaveManager.instance.SaveGame();
        SceneLoader.Instance.LoadSceneByIndex(1);
    }

    public void LoadStage()
    {
        PauseManager.instance.ResumeGame();
        SaveManager.instance.LoadGame(1);
    }

    public void SortAll()
    {
        RobotBuddy[] allShelver = FindObjectsByType<RobotBuddy>();
        foreach (RobotBuddy buddy in allShelver)
        {
            if (!buddy.enabled) continue;

            buddy.isResetting = true;
        }

        RobotBuddyPile[] allPilers = FindObjectsByType<RobotBuddyPile>();
        foreach (RobotBuddyPile buddy in allPilers)
        {
            if (!buddy.enabled) continue;

            buddy.isResetting = true;
        }

        Item[] allItems = FindObjectsByType<Item>();
        foreach (Item item in allItems)
        {
            if (item == null) continue;
            if (item.IsHeld) continue;
            if (item.GetComponentInParent<ItemChecker>()) continue;

            ItemSpawner spawner = item.GetComponentInParent<ItemSpawner>();
            if (spawner == null) continue;

            item.transform.SetParent(playerInteraction.HoldPoint);
            item.gameObject.SetActive(false);
            item.Held(true, playerInteraction.transform);
            playerInteraction.heldItems.Add(item.gameObject);
        }

        playerInteraction.heldItems = playerInteraction.heldItems
            .Where(item => item != null)
            .OrderBy(item => item.name)
            .ToList();

        if (playerInteraction.heldItems[0] == null) return;

        playerInteraction.heldObject = playerInteraction.heldItems[0];
        playerInteraction.heldObject.SetActive(true);
        openPanel = false;
        OpenEditorPanel(openPanel);

        StartCoroutine(ActivateSkill3Routine());
    }

    IEnumerator ActivateSkill3Routine()
    {
        ItemChecker[] shelves = FindObjectsByType<ItemChecker>()
            .OrderByDescending(shelf => shelf.heldItems.Count)
            .ToArray();

        if (shelves.Length == 0) yield break;

        playerInteraction.pickupSpeed = 1000;
        playerInteraction.switchDelay = 0;

        for (int i = 0; i < playerInteraction.heldItems.Count; i++)
        {
            if (playerInteraction.heldObject != null &&
            playerInteraction.heldItems.Remove(playerInteraction.heldObject))
            {
                playerInteraction.heldItems.Insert(0, playerInteraction.heldObject);
            }

            GameObject heldItem = playerInteraction.heldItems[0];

            if (heldItem == null)
            {
                playerInteraction.heldItems.Remove(heldItem);
                continue;
            }

            Item item = heldItem.GetComponent<Item>();

            if (item == null || item.Data == null) continue;

            ItemChecker matchingShelf = null;

            foreach (ItemChecker shelf in shelves)
            {
                if (shelf == null) continue;

                if (shelf.IsItemValid(item))
                {
                    matchingShelf = shelf;
                    break;
                }
                else
                {
                    continue;
                }
            }

            if (matchingShelf == null) continue;

            yield return new WaitUntil(() => !matchingShelf.isPlacingItem && !playerInteraction.isPickingUp && !playerInteraction.isSwitching);

            // Small delay before placing each item.
            yield return new WaitForSeconds(0.1f);

            playerInteraction.RemoveItemFromPlayer(heldItem);
            matchingShelf.moveSpeed = 1000f;
            matchingShelf.PlaceItem(item);

            yield return new WaitUntil(() => !matchingShelf.isPlacingItem && !playerInteraction.isPickingUp && !playerInteraction.isSwitching);
            
            matchingShelf.moveSpeed = matchingShelf.initialMoveSpeed;
        }

        playerInteraction.pickupSpeed = 25;
        playerInteraction.switchDelay = 0.05f;

        if (playerInteraction.heldItems.Count > 0)
        {
            SortAll();
        }
    }
}



