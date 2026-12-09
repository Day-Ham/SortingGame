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

    private PlayerSkills skills;
    private PlayerUpgrade upgrades;
    private CurrencyAndShelvedCountManager currencyAndShelvedManager;
    private PlayerInput playerInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        skills = FindAnyObjectByType<PlayerSkills>(); 
        upgrades = FindAnyObjectByType<PlayerUpgrade>();
        playerInput = FindAnyObjectByType<PlayerInput>();
        currencyAndShelvedManager = FindAnyObjectByType<CurrencyAndShelvedCountManager>();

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
}
