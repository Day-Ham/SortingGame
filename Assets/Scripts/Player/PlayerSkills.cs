using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerSkills : MonoBehaviour
{
    [Header("Skill 1")]
    [SerializeField] private float highlightDuration = 10;
    private float highlightTimer;
    [SerializeField] private float skill1Cooldown = 100f;
    private float skill1CooldownTimer;
    [SerializeField] private int skill1Level;
    [SerializeField] private int skill1LevelMax = 5;
    [SerializeField] private int skill1InitialPrice;
    [SerializeField] private int skill1CurrentPrice;
    [SerializeField] private string highlightLayerName = "Highlight";
    [SerializeField] private string shelfHighlightLayerName = "ShelfHighlight";
    private int highlightLayer;
    private int shelfHighlightLayer;
    private List<GameObject> highlightedObjects = new List<GameObject>();
    private Dictionary<GameObject, int> originalLayers = new Dictionary<GameObject, int>();
    [SerializeField] private GameObject skill1Icon;
    [SerializeField] private TMP_Text skill1DescriptionText;
    [SerializeField] private TMP_Text skill1CooldownText;
    [SerializeField] private Slider skill1CooldownSlider;
    [SerializeField] private TMP_Text skill1PriceText;
    [SerializeField] private Slider skill1BuySlider;
    [SerializeField] private Button skill1BuyBtn;
    [SerializeField] private ParticleSystem highlightParticles;

    [Header("Skill 2")]
    [SerializeField] private float skill2Cooldown = 110f;
    private float skill2CooldownTimer;
    [SerializeField] private int skill2Level;
    [SerializeField] private int skill2LevelMax = 5;
    [SerializeField] private int skill2InitialPrice;
    [SerializeField] private int skill2CurrentPrice;
    [SerializeField] private GameObject skill2Icon;
    [SerializeField] private TMP_Text skill2CooldownText;
    [SerializeField] private Slider skill2CooldownSlider;
    [SerializeField] private TMP_Text skill2PriceText;
    [SerializeField] private Slider skill2BuySlider;
    [SerializeField] private Button skill2BuyBtn;

    [Header("Skill 2 Float")]
    [SerializeField] private float floatHeight = 0.5f;
    [SerializeField] private float floatDuration = 0.35f;
    [SerializeField] private float hoverDuration = 0.15f;

    [Header("Skill 2 Effects")]
    [SerializeField] private GameObject effectPrefab;
    [SerializeField] private float effectTravelDuration = 0.35f;
    [SerializeField] private float effectStartHeight = 1f;
    [SerializeField] private float effectPulseScale = 1.15f;
    [SerializeField] private float effectPulseDuration = 0.5f;

    [Header("Skill 2 Spin")]
    [SerializeField] private float minSpinTurns = 0.5f;
    [SerializeField] private float maxSpinTurns = 1.5f;
    [Tooltip("Time for one spin cycle. Higher = slower rotation.")]
    [SerializeField] private float spinCycleDuration = 0.9f;

    [Header("Skill 2 Lines")]
    [SerializeField] private Material lineMaterial;
    [SerializeField] private Color lineColor = Color.cyan;
    [SerializeField] private float lineWidth = 0.05f;

    [Header("Skill 2 Travel")]
    [SerializeField] private float playerTravelDuration = 0.35f;
    [SerializeField] private float playerTravelHeight = 1f;

    private List<GameObject> skill2Effects = new List<GameObject>();
    private List<LineRenderer> skill2Lines = new List<LineRenderer>();
    private Dictionary<Item, GameObject> skill2EffectByItem = new Dictionary<Item, GameObject>();
    private Dictionary<Item, LineRenderer> skill2LineByItem = new Dictionary<Item, LineRenderer>();
    private Dictionary<Item, Vector3> skill2SpinSpeeds = new Dictionary<Item, Vector3>();
    private bool skill2LinesActive;
    private Material runtimeLineMaterial;

    [Header("Skill 3")]
    [SerializeField] private float skill3Cooldown = 120f;
    private float skill3CooldownTimer;
    [SerializeField] private int skill3Level;
    [SerializeField] private int skill3LevelMax = 5;
    [SerializeField] private int skill3InitialPrice;
    [SerializeField] private int skill3CurrentPrice;
    [SerializeField] private GameObject skill3Icon;
    [SerializeField] private TMP_Text skill3CooldownText;
    [SerializeField] private Slider skill3CooldownSlider;
    [SerializeField] private TMP_Text skill3PriceText;
    [SerializeField] private Slider skill3BuySlider;
    [SerializeField] private Button skill3BuyBtn;

    [Header("Skill 3 Placement")]
    [Tooltip("Where items fly to before being placed on a shelf.")]
    [SerializeField] private Transform skill3StagingPoint;
    [Tooltip("Delay before each item is placed by Skill 3.")]
    [SerializeField] private float skill3ItemDelay = 0.25f;
    [Tooltip("How long each item takes to tween to the staging point.")]
    [SerializeField] private float skill3TravelDuration = 0.35f;
    [Tooltip("How long the staging point takes to scale up when the skill starts.")]
    [SerializeField] private float skill3StagingShowDuration = 0.25f;
    [Tooltip("How long the staging point takes to scale back down when the skill ends.")]
    [SerializeField] private float skill3StagingHideDuration = 0.2f;

    private bool skill3Used;
    private Vector3 stagingPointScale = Vector3.one;

    [Header("Skill 4")]
    [SerializeField] private float boostDuration = 15f;
    private float boostTimer;
    [SerializeField] private float skill4Cooldown = 120f;
    private float skill4CooldownTimer;
    [SerializeField] private int skill4Level;
    [SerializeField] private int skill4LevelMax = 5;
    [SerializeField] private int skill4InitialPrice;
    [SerializeField] private int skill4CurrentPrice;
    [SerializeField] private GameObject skill4Icon;
    [SerializeField] private TMP_Text skill4DescriptionText;
    [SerializeField] private TMP_Text skill4CooldownText;
    [SerializeField] private Slider skill4CooldownSlider;
    [SerializeField] private TMP_Text skill4PriceText;
    [SerializeField] private Slider skill4BuySlider;
    [SerializeField] private Button skill4BuyBtn;
    [SerializeField] private float initialSpeed = 2f;
    [SerializeField] private float boostedSpeed = 7f;

    [Header("Points")]
    [SerializeField] private int totalPointsSpent;

    [Header("Reset")]
    [SerializeField] private Button resetButton;
    public GameObject resetPrompt;
    [SerializeField] private Button confirmResetButton;
    [SerializeField] private Button cancelResetButton;

    [Header("Other UI Elements")]
    public GameObject skillsMenu;
    [SerializeField] private Button closeButton;
    public bool isSecondarySelected;
    [SerializeField] private GameObject quickPrompt;
    private TMP_Text promptText;
    [SerializeField] private GameObject demoPrompt;
    private TMP_Text demoPromptText;

    [Header("Steam Manager Check")]
    [SerializeField] private bool skillUsed;

    //References
    private PlayerInteraction playerInteraction;
    private CurrencyAndShelvedCountManager currencyAndShelvedManager;
    private RobotBuddySpawner robotBuddySpawner;

    private void Awake()
    {
        highlightLayer = LayerMask.NameToLayer(highlightLayerName);
        shelfHighlightLayer = LayerMask.NameToLayer(shelfHighlightLayerName);

        playerInteraction = GetComponent<PlayerInteraction>();
        currencyAndShelvedManager = FindAnyObjectByType<CurrencyAndShelvedCountManager>();
        robotBuddySpawner = FindAnyObjectByType<RobotBuddySpawner>();

        if (skill3StagingPoint != null)
        {
            stagingPointScale = skill3StagingPoint.localScale;
            skill3StagingPoint.localScale = Vector3.zero;
        }
    }

    private void Start()
    {
        resetButton.onClick.AddListener(OpenResetPrompt);
        confirmResetButton.onClick.AddListener(ResetSkills);
        cancelResetButton.onClick.AddListener(CloseResetPrompt);
        closeButton.onClick.AddListener(CloseSkillsMenu);

        skill1BuyBtn.onClick.AddListener(BuySkill1);
        skill2BuyBtn.onClick.AddListener(BuySkill2);
        skill3BuyBtn.onClick.AddListener(BuySkill3);
        skill4BuyBtn.onClick.AddListener(BuySkill4);

        skill1CooldownSlider.value = 1f;
        skill2CooldownSlider.value = 1f;
        skill3CooldownSlider.value = 1f;
        skill4CooldownSlider.value = 1f;

        promptText = quickPrompt.GetComponent<TMP_Text>();
        demoPromptText = demoPrompt.GetComponent<TMP_Text>();

        OnLoading();
        UpdateAllUI();

        isSecondarySelected = false;
    }

    private void Update()
    {
        if (skill2LinesActive)
            UpdateSkillLines();

        UpdateSkillSpins();

        if (UserInput.instance == null && PauseManager.instance == null) return;

        if (UserInput.instance.ResetBindingsInput)
        {
            if (skillsMenu.activeInHierarchy && !resetPrompt.activeInHierarchy)
                OpenResetPrompt();
        }

        if (UserInput.instance.EscapeInput)
        {
            if (isSecondarySelected)
            {
                SetsUIElementToSelectOnInteraction setUI = skillsMenu.GetComponent<SetsUIElementToSelectOnInteraction>();
                if (setUI == null) return;
                setUI.ReturnToParent();
                return;
            }

            if (resetPrompt.activeInHierarchy)
            {
                CloseResetPrompt();
                return;
            }
            else if (skillsMenu.activeInHierarchy)
            {
                CloseSkillsMenu();
            }
        }

        if (UserInput.instance.SkillInput && !PauseManager.instance.isPaused && !isSecondarySelected)
        {
            if (!skillsMenu.activeInHierarchy)
            {
                OpenSkillsMenu();
            }
            else if (skillsMenu.activeInHierarchy && !resetPrompt.activeInHierarchy)
            {
                CloseSkillsMenu();
            }
        }

        if (UserInput.instance != null)
        {
            if (UserInput.instance.Skill1Input)
            {
                ActivateSkill1();
            }

            if (UserInput.instance.Skill2Input)
            {
                ActivateSkill2();
            }

            if (UserInput.instance.Skill3Input)
            {
                ActivateSkill3();
            }

            if (UserInput.instance.Skill4Input)
            {
                ActivateSkill4();
            }
        }

        for (int i = highlightedObjects.Count - 1; i >= 0; i--)
        {
            GameObject obj = highlightedObjects[i];

            if (obj == null)
            {
                highlightedObjects.RemoveAt(i);
                continue;
            }

            if (obj.transform.IsChildOf(playerInteraction.transform))
            {
                RestoreLayer(obj);
                highlightedObjects.RemoveAt(i);
            }
        }

        if (highlightTimer > 0f)
        {
            highlightTimer -= Time.deltaTime;

            if (highlightTimer <= 0f)
            {
                highlightTimer = 0f;
                ClearHighlights();
            }
        }

        if (boostTimer > 0f)
        {
            boostTimer -= Time.deltaTime;

            if (boostTimer <= 0f)
            {
                boostTimer = 0f;
                EndRobotBuddyBoost();
            }
        }

        if (skill1CooldownTimer > 0f)
        {
            skill1CooldownTimer -= Time.deltaTime;

            UpdateCooldownSlider(skill1CooldownSlider, skill1Cooldown, skill1CooldownTimer);
    
            if (skill1CooldownTimer <= 0f)
            {
                skill1CooldownTimer = 0f;
                skill1CooldownSlider.value = 1f;
            }
        }

        if (skill2CooldownTimer > 0f)
        {
            skill2CooldownTimer -= Time.deltaTime;

            UpdateCooldownSlider(skill2CooldownSlider, skill2Cooldown, skill2CooldownTimer);

            if (skill2CooldownTimer <= 0f)
            {
                skill2CooldownTimer = 0f;
                skill2CooldownSlider.value = 1f;
            }
        }

        if (skill3CooldownTimer > 0f)
        {
            skill3CooldownTimer -= Time.deltaTime;

            UpdateCooldownSlider(skill3CooldownSlider, skill3Cooldown, skill3CooldownTimer);

            if (skill3CooldownTimer <= 0f)
            {
                skill3CooldownTimer = 0f;
                skill3CooldownSlider.value = 1f;
            }
        }

        if (skill4CooldownTimer > 0f)
        {
            skill4CooldownTimer -= Time.deltaTime;

            UpdateCooldownSlider(skill4CooldownSlider, skill4Cooldown, skill4CooldownTimer);

            if (skill4CooldownTimer <= 0f)
            {
                skill4CooldownTimer = 0f;
                skill4CooldownSlider.value = 1f;
            }
        }
    }

    #region Skill 1
    private void ActivateSkill1()
    {
        if (skill1Level <= 0)
            return;

        if (skill1CooldownTimer > 0f)
        {
            if (promptText != null)
                promptText.text = "Sonar Scan is on cooldown";

            quickPrompt.SetActive(true);
            return;
        }

        if (playerInteraction.heldObject == null)
            return;

        Item heldItem = playerInteraction.heldObject.GetComponent<Item>();

        if (heldItem == null || heldItem.Data == null)
            return;

        ClearHighlights();

        if (highlightParticles != null)
        {
            highlightParticles.Clear();
            highlightParticles.Play();
        }

        Item[] allItems = FindObjectsByType<Item>();

        foreach (Item item in allItems)
        {
            if (item.Data == null)
                continue;

            if (item.Data.displayName != heldItem.Data.displayName)
                continue;

            if (item.gameObject == playerInteraction.heldObject)
                continue;

            ItemChecker shelf = item.GetComponentInParent<ItemChecker>();

            if (shelf != null)
            {
                HighlightObject(item.gameObject, shelfHighlightLayer);
            }
            else
            {
                HighlightObject(item.gameObject, highlightLayer);
            }
        }

        highlightTimer = highlightDuration;
        skill1CooldownTimer = skill1Cooldown;

        skillUsed = true;

        if(SteamManager.instance != null)
            SteamManager.instance.SkillWasUsed();
    }


    private void HighlightObject(GameObject obj, int layer)
    {
        if (layer == -1)
            return;

        if (highlightedObjects.Count == 0 && AudioManager.Instance != null)
            AudioManager.Instance.Play("Sonar");

        SetHighlightLayer(obj, layer);

        highlightedObjects.Add(obj);
    }

    private void SetHighlightLayer(GameObject obj, int layer)
    {
        if (!originalLayers.ContainsKey(obj))
        {
            originalLayers[obj] = obj.layer;
        }

        obj.layer = layer;

        foreach (Transform child in obj.transform)
        {
            SetHighlightLayer(child.gameObject, layer);
        }
    }

    private void ClearHighlights()
    {
        foreach (GameObject obj in highlightedObjects)
        {
            if (obj != null)
            {
                RestoreLayer(obj);
            }
        }

        highlightedObjects.Clear();
        originalLayers.Clear();
    }

    private void RestoreLayer(GameObject obj)
    {
        if (originalLayers.TryGetValue(obj, out int originalLayer))
        {
            obj.layer = originalLayer;
            originalLayers.Remove(obj);
        }

        foreach (Transform child in obj.transform)
        {
            RestoreLayer(child.gameObject);
        }
    }

    public void BuySkill1()
    {
        if (skill1Level >= skill1LevelMax) return;

        if(DemoManager.instance != null && DemoManager.instance.isDemo)
        {
            if (skill1Level >= DemoManager.instance.maxLevel)
            {
                if (demoPromptText != null)
                    demoPromptText.text = "Get the full game to experience more!";

                demoPrompt.SetActive(true);
                return;
            }
        }

        if (currencyAndShelvedManager.skillPoints < skill1CurrentPrice)
            return;

        currencyAndShelvedManager.ChangeSkillPoints(-skill1CurrentPrice);

        totalPointsSpent += skill1CurrentPrice;

        skill1Level++;

        if (skill1Level == 1)
        {
            skill1Icon.SetActive(true);
            skill1CooldownText.text = $"Cooldown: {skill1Cooldown}s";
        }
        else 
        {
            skill1Cooldown -= 20f;
            highlightDuration += 5f;
        }

        skill1CurrentPrice += Mathf.CeilToInt(skill1CurrentPrice * 0.5f);

        UpdateAllUI();

        FillBuySlider(skill1BuySlider, skill1Level, skill1LevelMax);

        if (SteamManager.instance != null)
            SteamManager.instance.SkillPurchased(1, skill1Level, skill1LevelMax);

        if (SaveManager.instance != null)
            SaveManager.instance.SaveGame();
    }
    #endregion

    #region Skill 2
    private void ActivateSkill2()
    {
        if (skill2Level <= 0)
            return;

        if (skill2CooldownTimer > 0f)
        {
            if (promptText != null)
                promptText.text = "Tractor Beam is on cooldown";

            quickPrompt.SetActive(true);
            return;
        }

        if (playerInteraction.heldItems.Count >= playerInteraction.MaxHeldItems)
        {
            if (promptText != null)
                promptText.text = "Inventory is full";

            quickPrompt.SetActive(true);
            return;
        }

        if (playerInteraction.heldObject == null)
        {
            if (promptText != null)
                promptText.text = "No held item";

            quickPrompt.SetActive(true);
            return;
        }

        Item heldItem = playerInteraction.heldObject.GetComponent<Item>();

        if (heldItem == null || heldItem.Data == null)
            return;

        string displayName = heldItem.Data.displayName;

        Item[] allItems = FindObjectsByType<Item>();

        StartCoroutine(PickUpMatchingItems(displayName, allItems));

        skillUsed = true;

        if (SteamManager.instance != null)
            SteamManager.instance.SkillWasUsed();

        skill2CooldownTimer = skill2Cooldown;
    }

    private IEnumerator PickUpMatchingItems(string displayName, Item[] allItems)
    {
        // Gather the matching loose items that will actually fit in the inventory.
        List<Item> targets = new List<Item>();
        int openSlots = playerInteraction.MaxHeldItems - playerInteraction.heldItems.Count;

        if (openSlots > 0)
        {
            foreach (Item item in allItems)
            {
                if (targets.Count >= openSlots)
                    break;

                if (item == null || item.Data == null)
                    continue;

                if (item.Data.displayName != displayName)
                    continue;

                if (playerInteraction.heldItems.Contains(item.gameObject))
                    continue;

                // Only pick up items that are not on a shelf.
                if (item.GetComponentInParent<ItemChecker>() != null)
                    continue;

                targets.Add(item);
            }
        }

        if (targets.Count == 0)
        {
            promptText = quickPrompt.GetComponent<TMP_Text>();
            if (promptText != null)
                promptText.text = "All " + displayName + " items have already been collected";
            
            quickPrompt.SetActive(true);
            yield break;
        }
        // Instantly freeze all targets on activation.
        foreach (Item item in targets)
        {
            if (item == null)
                continue;

            item.isFinishPulsing = true;

            Rigidbody rb = item.GetComponent<Rigidbody>();
            if (rb != null)
                rb.isKinematic = true;
        }

        CreateSkillEffects(targets);

        if (targets.Count > 0 && effectPrefab != null)
        {
            yield return new WaitForSeconds(effectTravelDuration);

            // Attach each effect to its target so it follows the item.
            for (int i = 0; i < skill2Effects.Count && i < targets.Count; i++)
            {
                if (skill2Effects[i] == null || targets[i] == null)
                    continue;

                skill2Effects[i].transform.SetParent(targets[i].transform, true);
                PulseSkillEffect(skill2Effects[i]);
            }

            // Spin the target items continuously while they float and travel.
            SpinSkillItems(targets, spinCycleDuration);
        }

        // Float all matching items up together.
        foreach (Item item in targets)
        {
            if (item == null)
                continue;

            item.transform.DOMove(item.transform.position + Vector3.up * floatHeight, floatDuration)
                .SetEase(Ease.OutQuad)
                .SetLink(item.gameObject);
        }

        if (targets.Count > 0)
            yield return new WaitForSeconds(floatDuration + hoverDuration);

        // Then send them toward the player one by one.
        foreach (Item item in targets)
        {
            if (item == null)
                continue;

            if (playerInteraction.heldItems.Count >= playerInteraction.MaxHeldItems)
                break;

            // Wait for any active pickup/switch to finish.
            yield return new WaitUntil(() => !playerInteraction.isPickingUp && !playerInteraction.isSwitching);

            if (item == null || playerInteraction.heldItems.Contains(item.gameObject))
                continue;

            // Restore the item's original layer and remove its highlight.
            RestoreLayer(item.gameObject);
            highlightedObjects.Remove(item.gameObject);

            // Fly to the hold point (hand) instead of the player body.
            Vector3 playerTarget = playerInteraction.HoldPoint != null
                ? playerInteraction.HoldPoint.position
                : transform.position + Vector3.up * playerTravelHeight;
            item.transform.DOMove(playerTarget, playerTravelDuration)
                .SetEase(Ease.InQuad)
                .SetLink(item.gameObject);
            yield return new WaitForSeconds(playerTravelDuration);

            // Stop the continuous spin now that it's being registered.
            item.transform.DOKill();

            item.isFinishPulsing = false;

            // Skill 2 absorbs the item at the hand, without the hand lerp.
            playerInteraction.AbsorbItem(item);
            DisableSkillEffect(item);
            DisableSkillLine(item);
            skill2SpinSpeeds.Remove(item);
        }

        // Stop any spins on targets that didn't get absorbed.
        foreach (Item item in targets)
        {
            if (item != null)
                item.transform.DOKill();
        }

        ClearSkillEffects();
    }

    private Vector3 GetSkillOrigin()
    {
        if (playerInteraction != null && playerInteraction.HoldPoint != null)
            return playerInteraction.HoldPoint.position;

        return transform.position + Vector3.up * effectStartHeight;
    }

    private void CreateSkillEffects(List<Item> targets)
    {
        ClearSkillEffects();

        if (effectPrefab == null)
            return;

        Vector3 start = GetSkillOrigin();

        foreach (Item item in targets)
        {
            if (item == null)
                continue;

            Vector3 targetPosition = item.transform.position;
            GameObject effect = Instantiate(effectPrefab, start, Quaternion.identity);

            // The prefab can be left disabled; enable it when the skill activates it.
            effect.SetActive(true);
            PulseSkillEffect(effect);

            skill2Effects.Add(effect);
            skill2EffectByItem[item] = effect;

            LineRenderer line = CreateSkillLine(start);
            skill2Lines.Add(line);
            skill2LineByItem[item] = line;

            effect.transform.DOMove(targetPosition, effectTravelDuration)
                .SetEase(Ease.InQuad)
                .SetLink(effect);
        }

        skill2LinesActive = skill2Lines.Count > 0;
    }

    private void PulseSkillEffect(GameObject effect)
    {
        if (effect == null)
            return;

        effect.transform.DOKill();

        Vector3 baseScale = effect.transform.localScale;
        effect.transform
            .DOScale(baseScale * effectPulseScale, effectPulseDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(effect);
    }

    private void SpinSkillItems(List<Item> targets, float duration)
    {
        float cycle = Mathf.Max(0.01f, duration);

        foreach (Item item in targets)
        {
            if (item == null)
                continue;

            float spinX = Random.Range(minSpinTurns, maxSpinTurns) * (Random.value < 0.5f ? -1f : 1f);
            float spinY = Random.Range(minSpinTurns, maxSpinTurns) * (Random.value < 0.5f ? -1f : 1f);
            float spinZ = Random.Range(minSpinTurns, maxSpinTurns) * (Random.value < 0.5f ? -1f : 1f);

            skill2SpinSpeeds[item] = new Vector3(spinX, spinY, spinZ) * 360f / cycle;
        }
    }

    private void UpdateSkillSpins()
    {
        if (skill2SpinSpeeds.Count == 0)
            return;

        foreach (var pair in skill2SpinSpeeds)
        {
            Item item = pair.Key;
            if (item == null)
                continue;

            item.transform.localEulerAngles += pair.Value * Time.deltaTime;
        }
    }

    private LineRenderer CreateSkillLine(Vector3 start)
    {
        GameObject lineObject = new GameObject("Skill2Line");
        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.useWorldSpace = true;
        line.startWidth = lineWidth;
        line.endWidth = lineWidth;
        line.startColor = lineColor;
        line.endColor = lineColor;
        line.SetPosition(0, start);
        line.SetPosition(1, start);

        if (lineMaterial != null)
        {
            line.material = lineMaterial;
        }
        else
        {
            if (runtimeLineMaterial == null)
            {
                Shader shader = Shader.Find("Sprites/Default");
                if (shader != null)
                    runtimeLineMaterial = new Material(shader);
            }

            if (runtimeLineMaterial != null)
                line.material = runtimeLineMaterial;
        }

        return line;
    }

    private void UpdateSkillLines()
    {
        Vector3 start = GetSkillOrigin();

        for (int i = 0; i < skill2Lines.Count; i++)
        {
            LineRenderer line = skill2Lines[i];
            if (line == null)
                continue;

            if (!line.enabled)
                continue;

            if (i >= skill2Effects.Count || skill2Effects[i] == null)
            {
                line.enabled = false;
                continue;
            }

            line.SetPosition(0, start);
            line.SetPosition(1, skill2Effects[i].transform.position);
        }
    }

    private void DisableSkillEffect(Item item)
    {
        if (item == null)
            return;

        if (skill2EffectByItem.TryGetValue(item, out GameObject effect))
        {
            skill2EffectByItem.Remove(item);

            if (effect != null)
            {
                effect.transform.DOKill();
                effect.SetActive(false);
            }
        }
    }

    private void DisableSkillLine(Item item)
    {
        if (item == null)
            return;

        if (skill2LineByItem.TryGetValue(item, out LineRenderer line))
        {
            skill2LineByItem.Remove(item);

            if (line != null)
                line.enabled = false;
        }
    }

    private void ClearSkillEffects()
    {
        skill2LinesActive = false;

        foreach (LineRenderer line in skill2Lines)
        {
            if (line != null)
                Destroy(line.gameObject);
        }

        foreach (GameObject effect in skill2Effects)
        {
            if (effect != null)
                Destroy(effect);
        }

        skill2Lines.Clear();
        skill2Effects.Clear();
        skill2EffectByItem.Clear();
        skill2LineByItem.Clear();
        skill2SpinSpeeds.Clear();
    }

    public void BuySkill2()
    {
        if (skill2Level >= skill2LevelMax) return;

        if (DemoManager.instance != null && DemoManager.instance.isDemo)
        {
            if (skill2Level >= DemoManager.instance.maxLevel)
            {
                if (demoPromptText != null)
                    demoPromptText.text = "Get the full game to experience more!";

                demoPrompt.SetActive(true);
                return;
            }
        }

        if (currencyAndShelvedManager.skillPoints < skill2CurrentPrice)
            return;

        currencyAndShelvedManager.ChangeSkillPoints(-skill2CurrentPrice);
        totalPointsSpent += skill2CurrentPrice;

        skill2Level++;

        if (skill2Level == 1)
        {
            skill2Icon.SetActive(true);
            skill2CooldownText.text = $"Cooldown: {skill2Cooldown}s";
        }
        else
        {
            skill2Cooldown = Mathf.RoundToInt(skill2Cooldown - 16.25f);
        }

        skill2CurrentPrice += Mathf.CeilToInt(skill2CurrentPrice * 0.5f);

        UpdateAllUI();

        FillBuySlider(skill2BuySlider, skill2Level, skill2LevelMax);

        if (SteamManager.instance != null)
            SteamManager.instance.SkillPurchased(2, skill2Level, skill2LevelMax);
        

        if (SaveManager.instance != null)
            SaveManager.instance.SaveGame();
    }
    #endregion

    #region Skill 3
    public void ActivateSkill3()
    {
        if (skill3Level <= 0)
            return;

        if (skill3CooldownTimer > 0f)
        {
            if (promptText != null)
                promptText.text = "Quantum Portal is on cooldown";

            quickPrompt.SetActive(true);
            return;
        }
            

        if (playerInteraction.heldItems.Count == 0)
        {
            if (promptText != null)
                promptText.text = "No held item";

            quickPrompt.SetActive(true);
            return;
        }

        skill3Used = false;
        ShowStagingPoint();

        StartCoroutine(ActivateSkill3Routine());
    }

    private void ShowStagingPoint()
    {
        if (skill3StagingPoint == null)
            return;

        skill3StagingPoint.DOKill();
        skill3StagingPoint.localScale = Vector3.zero;
        skill3StagingPoint
            .DOScale(stagingPointScale, skill3StagingShowDuration)
            .SetEase(Ease.OutBack)
            .SetLink(skill3StagingPoint.gameObject);
    }

    private void HideStagingPoint()
    {
        if (skill3StagingPoint == null)
            return;

        skill3StagingPoint.DOKill();
        skill3StagingPoint
            .DOScale(Vector3.zero, skill3StagingHideDuration)
            .SetEase(Ease.InBack)
            .SetLink(skill3StagingPoint.gameObject);
    }

    IEnumerator ActivateSkill3Routine()
    {
        ItemChecker[] shelves = FindObjectsByType<ItemChecker>()
            .OrderByDescending(shelf => shelf.heldItems.Count) 
            .ToArray();

        if (shelves.Length == 0)
        {
            HideStagingPoint();
            yield break;
        }

        List<GameObject> backpackItems = new List<GameObject>(playerInteraction.heldItems);
        bool isShelved = false;

        for (int i = 0; i<backpackItems.Count; i++)
        {
            GameObject heldItem = backpackItems[i];

            if (heldItem == null) continue;
            
            Item item = heldItem.GetComponent<Item>();

            if (item == null || item.Data == null) continue;

            ItemChecker matchingShelf = null;

            bool assignedtoBuddy = false;
            foreach (ItemChecker shelf in shelves)
            {
                if (shelf == null) continue;

                if (!shelf.IsItemValid(item)) continue;

                if (shelf.isAssignedToBuddy)
                {
                    assignedtoBuddy = true;
                    continue;
                }

                matchingShelf = shelf;
                break;
            }

            if (matchingShelf == null)
            {
                if (assignedtoBuddy)
                    promptText.text = "Robot Buddy is using the shelf. Switching to next item";
                else
                    promptText.text = "No available shelf. Switching to next item";

                if (i < backpackItems.Count - 1)
                {
                    quickPrompt.SetActive(true);

                    playerInteraction.SwitchItem(i + 1);
                    yield return new WaitUntil(() => !playerInteraction.isSwitching);
                }

                continue;
            }

            if (playerInteraction.heldObject != heldItem)
            {
                int itemIndex = playerInteraction.heldItems.IndexOf(heldItem);

                if (itemIndex >= 0)
                {
                    int currentIndex = playerInteraction.heldItems.IndexOf(playerInteraction.heldObject);
                    int targetIndex = playerInteraction.heldItems.IndexOf(heldItem);

                    if (targetIndex >= 0 && currentIndex >= 0)
                    {
                        int direction = targetIndex - currentIndex;

                        if (direction != 0)
                        {
                            playerInteraction.SwitchItem(direction > 0 ? 1 : -1);

                            yield return new WaitUntil(() => !playerInteraction.isSwitching);
                        }
                    }
                }
            }

            yield return new WaitUntil(() => !matchingShelf.isPlacingItem && !playerInteraction.isPickingUp && !playerInteraction.isSwitching);

           
            // Small delay before placing each item.
            if (skill3ItemDelay > 0f)
                yield return new WaitForSeconds(skill3ItemDelay);

            // Tween the item to the staging point.
            if (skill3StagingPoint != null)
            {
                heldItem.SetActive(true);

                yield return heldItem.transform
                    .DOMove(skill3StagingPoint.position, skill3TravelDuration)
                    .SetEase(Ease.InOutSine)
                    .SetLink(heldItem)
                    .WaitForCompletion();
            }

            playerInteraction.RemoveItemFromPlayer(heldItem);
            matchingShelf.PlaceItem(item);

            skill3Used = true;
            skillUsed = true;
            isShelved = true;

            if (SteamManager.instance != null)
                SteamManager.instance.SkillWasUsed();

            skill3CooldownTimer = skill3Cooldown;

            yield return new WaitUntil(() => !matchingShelf.isPlacingItem && !playerInteraction.isPickingUp && !playerInteraction.isSwitching);
        }

        if (!isShelved)
        {
            if (promptText != null)
                promptText.text = "No available shelves to put " + playerInteraction.heldObject.GetComponent<Item>().Data.displayName;

            quickPrompt.SetActive(true);
        }

        HideStagingPoint();
    }

    public void BuySkill3()
    {
        if (skill3Level >= skill3LevelMax) return;

        if (DemoManager.instance != null && DemoManager.instance.isDemo)
        {
            if (skill3Level >= DemoManager.instance.maxLevel)
            {
                if (demoPromptText != null)
                    demoPromptText.text = "Get the full game to experience more!";

                demoPrompt.SetActive(true);
                return;
            }
        }

        if (currencyAndShelvedManager.skillPoints < skill3CurrentPrice)
            return;

        currencyAndShelvedManager.ChangeSkillPoints(-skill3CurrentPrice);
        totalPointsSpent += skill3CurrentPrice;

        skill3Level++;

        if (skill3Level == 1)
        {
            skill3Icon.SetActive(true);
            skill3CooldownText.text = $"Cooldown: {skill3Cooldown}s";
        }
        else
        {
            skill3Cooldown -= 20f;
        }

        skill3CurrentPrice += Mathf.CeilToInt(skill3CurrentPrice * 0.5f);

        UpdateAllUI();

        FillBuySlider(skill3BuySlider, skill3Level, skill3LevelMax);

        if (SteamManager.instance != null)
            SteamManager.instance.SkillPurchased(3, skill3Level, skill3LevelMax);

        if (SaveManager.instance != null)
            SaveManager.instance.SaveGame();
    }
    #endregion

    #region Skill 4
    private void ActivateSkill4()
    {
        if (skill4Level <= 0)
            return;

        if (skill4CooldownTimer > 0f)
        {
            if (promptText != null)
                promptText.text = "Skill 4 is on cooldown";

            quickPrompt.SetActive(true);
            return;
        }

        RobotBuddyPile[] pilers = FindObjectsByType<RobotBuddyPile>();

        if (pilers.Length == 0)
        {
            if (promptText != null)
                promptText.text = "There are no robot buddies to boost";

            quickPrompt.SetActive(true);
            return;
        }

        foreach (RobotBuddyPile piler in pilers)
        {
            NavMeshAgent agent = piler.GetComponent<NavMeshAgent>();

            agent.speed = boostedSpeed;
        }

        robotBuddySpawner.robotBuddySpeed = boostedSpeed;

        skillUsed = true;

        if (SteamManager.instance != null)
            SteamManager.instance.SkillWasUsed();

        boostTimer = boostDuration;
        skill4CooldownTimer = skill4Cooldown;
    }

    private void EndRobotBuddyBoost()
    {
        RobotBuddyPile[] pilers = FindObjectsByType<RobotBuddyPile>();
        
        foreach (RobotBuddyPile piler in pilers)
        {
            NavMeshAgent agent = piler.GetComponent<NavMeshAgent>();

            agent.speed = initialSpeed;
        }

        robotBuddySpawner.robotBuddySpeed = initialSpeed;
    }

    public void BuySkill4()
    {
        if (skill4Level >= skill4LevelMax) return;

        if (DemoManager.instance != null && DemoManager.instance.isDemo)
        {
            if (skill4Level >= DemoManager.instance.maxLevel)
            {
                if (demoPromptText != null)
                    demoPromptText.text = "Get the full game to experience more!";

                demoPrompt.SetActive(true);
                return;
            }
        }

        if (currencyAndShelvedManager.skillPoints < skill4CurrentPrice)
            return;

        currencyAndShelvedManager.ChangeSkillPoints(-skill4CurrentPrice);
        totalPointsSpent += skill4CurrentPrice;

        skill4Level++;

        if (skill4Level == 1)
        {
            skill4Icon.SetActive(true);
            skill4CooldownText.text = $"Cooldown: {skill4Cooldown}s";
        }
        else
        {
            skill4Cooldown -= 20f;
            boostDuration += 5f;
        }

        skill4CurrentPrice += Mathf.CeilToInt(skill4CurrentPrice * 0.5f);

        UpdateAllUI();

        FillBuySlider(skill4BuySlider, skill4Level, skill4LevelMax);

        if (SteamManager.instance != null)
            SteamManager.instance.SkillPurchased(4, skill4Level, skill4LevelMax);

        if (SaveManager.instance != null)
            SaveManager.instance.SaveGame();
    }
    #endregion

    private void UpdateUIPrices(int currentPrice, TMP_Text text, Button btn, int skillLevel, int maxLevel)
    {
        if (skillLevel >= maxLevel)
        {
            text.text = "MAX";
            text.color = Color.white;
            btn.interactable = false;
            return;
        }

        text.text = currentPrice.ToString("F0");

        if (currencyAndShelvedManager.skillPoints < currentPrice)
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

    private void UpdateAllUI(bool skillMaxed = false)
    {
        UpdateUIPrices(skill1CurrentPrice, skill1PriceText, skill1BuyBtn, skill1Level, skill1LevelMax);
        UpdateUIPrices(skill2CurrentPrice, skill2PriceText, skill2BuyBtn, skill2Level, skill2LevelMax);
        UpdateUIPrices(skill3CurrentPrice, skill3PriceText, skill3BuyBtn, skill3Level, skill3LevelMax);
        UpdateUIPrices(skill4CurrentPrice, skill4PriceText, skill4BuyBtn, skill4Level, skill4LevelMax);

        skill1DescriptionText.text = $"Highlights all items that are of the same type as the currently held item for {highlightDuration}s";
        skill1CooldownText.text = $"Cooldown: {skill1Cooldown}s";
        skill2CooldownText.text = $"Cooldown: {skill2Cooldown}s";
        skill3CooldownText.text = $"Cooldown: {skill3Cooldown}s";
        skill4DescriptionText.text = $"Speeds up the robot buddies for {boostDuration}s";
        skill4CooldownText.text = $"Cooldown: {skill4Cooldown}s";
    }

    #region Menu and Prompt Handling
    private void OpenSkillsMenu()
    {
        if (GameUIManager.instance != null)
        {
            GameUIManager.instance.SetAsCurrentOpenMenu(skillsMenu);
            UpdateAllUI();
        }
    }

    private void CloseSkillsMenu()
    {
        if (GameUIManager.instance != null)
        {
            GameUIManager.instance.CloseMenu(skillsMenu);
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
        if (GameUIManager.instance != null)
        {
            GameUIManager.instance.TweenClose(resetPrompt);
        }
    }
    #endregion

    public void OnLoading()
    {
        if (skill1Level > 0) skill1Icon.SetActive(true);
        else skill1Icon.SetActive(false);

        if (skill2Level > 0) skill2Icon.SetActive(true);
        else skill2Icon.SetActive(false);

        if (skill3Level > 0) skill3Icon.SetActive(true);
        else skill3Icon.SetActive(false);

        if (skill4Level > 0) skill4Icon.SetActive(true);
        else skill4Icon.SetActive(false);

        FillBuySlider(skill1BuySlider, skill1Level, skill1LevelMax);
        FillBuySlider(skill2BuySlider, skill2Level, skill2LevelMax);
        FillBuySlider(skill3BuySlider, skill3Level, skill3LevelMax);
        FillBuySlider(skill4BuySlider, skill4Level, skill4LevelMax);

        UpdateAllUI();

        if (SteamManager.instance != null)
        {
            if (skillUsed)
            {
                    SteamManager.instance.SkillWasUsed();
            }

            SteamManager.instance.SkillPurchased(1, skill1Level, skill1LevelMax);
            SteamManager.instance.SkillPurchased(2, skill2Level, skill2LevelMax);
            SteamManager.instance.SkillPurchased(3, skill3Level, skill3LevelMax);
            SteamManager.instance.SkillPurchased(4, skill4Level, skill4LevelMax);
        }
    }

    public void UpdateCooldownSlider(Slider slider, float cooldownTime, float cooldownTimer)
    {
        slider.value = 1f - (cooldownTimer / cooldownTime);
    }

    public void FillBuySlider(Slider slider, int slideValue, int maxValue)
    {
        slider.value = (float)slideValue / maxValue;
    }

    public void ResetSkills()
    {
        //Skill 1
        skill1Level = 0;
        skill1Icon.SetActive(false);
        highlightDuration = 10f;
        skill1Cooldown = 100f;
        skill1CurrentPrice = skill1InitialPrice;
        skill1BuySlider.value = 0f;

        //Skill 2
        skill2Level = 0;
        skill2Icon.SetActive(false); ;
        skill2Cooldown = 110f;
        skill2CurrentPrice = skill2InitialPrice;
        skill2BuySlider.value = 0f;

        //Skill 3
        skill3Level = 0;
        skill3Icon.SetActive(false);
        skill3Cooldown = 120f;
        skill3CurrentPrice = skill3InitialPrice;
        skill3BuySlider.value = 0f;
        EndRobotBuddyBoost();

        //Skill 4
        skill4Level = 0;
        skill4Icon.SetActive(false);
        boostDuration = 15f;
        skill4Cooldown = 120f;
        skill4CurrentPrice = skill4InitialPrice;
        skill4BuySlider.value = 0f;

        currencyAndShelvedManager.ChangeSkillPoints(totalPointsSpent);
        totalPointsSpent = 0;

        UpdateAllUI();
        CloseResetPrompt();
    }

    //QA EDITOR
    public void BuyMaxSkills()
    {
        ResetSkills();

        //Skill 1
        for (int i = 0; i<5; i++)
        {
            if (skill1Level >= 5) break;

            skill1Level++;

            if (skill1Level == 1)
            {
                skill1Icon.SetActive(true);
            }
            else
            {
                skill1Cooldown -= 20f;
                highlightDuration += 5f;
            }

            skill1CurrentPrice += Mathf.CeilToInt(skill1CurrentPrice * 0.5f);
            FillBuySlider(skill1BuySlider, skill1Level, skill1LevelMax);
            if (SteamManager.instance != null)
                SteamManager.instance.SkillPurchased(1, skill1Level, skill1LevelMax);
        }
        
        //Skill 2
        for (int i = 0; i<5; i++)
        {
            if (skill2Level >= 5) break;

            skill2Level++;

            if (skill2Level == 1)
            {
                skill2Icon.SetActive(true);
            }
            else
            {
                skill2Cooldown = Mathf.RoundToInt(skill2Cooldown - 16.25f);
            }

            skill2CurrentPrice += Mathf.CeilToInt(skill2CurrentPrice * 0.5f);
            FillBuySlider(skill2BuySlider, skill2Level, skill2LevelMax);
            if (SteamManager.instance != null)
                SteamManager.instance.SkillPurchased(2, skill2Level, skill2LevelMax);
        }

        //Skill 3
        for (int i = 0; i<5; i++)
        {
            if (skill3Level >= 5) break;

            skill3Level++;

            if (skill3Level == 1)
            {
                skill3Icon.SetActive(true);
            }
            else
            {
                skill3Cooldown -= 20f;
            }

            skill3CurrentPrice += Mathf.CeilToInt(skill3CurrentPrice * 0.5f);

            FillBuySlider(skill3BuySlider, skill3Level, skill3LevelMax);
            if (SteamManager.instance != null)
                SteamManager.instance.SkillPurchased(3, skill3Level, skill3LevelMax);
        }

        //Skill 4
        for (int i = 0; i < 5; i++)
        {
            if (skill4Level >= 5) break;

            skill4Level++;

            if (skill4Level == 1)
            {
                skill4Icon.SetActive(true);
            }
            else
            {
                skill4Cooldown -= 20f;
                boostDuration += 5f;
            }

            skill1CurrentPrice += Mathf.CeilToInt(skill4CurrentPrice * 0.5f);
            FillBuySlider(skill4BuySlider, skill4Level, skill4LevelMax);
            if (SteamManager.instance != null)
                SteamManager.instance.SkillPurchased(4, skill4Level, skill4LevelMax);
        }

        UpdateAllUI();
    }
}